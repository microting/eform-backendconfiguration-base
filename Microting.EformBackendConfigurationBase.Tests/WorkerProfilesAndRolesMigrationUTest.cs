/*
The MIT License (MIT)

Copyright (c) 2007 - 2022 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using NUnit.Framework;

// The raw SQL below concatenates only literals, table names, and the session sql_mode read back from the server.
#pragma warning disable EF1002, EF1003

// WorkerProfilesAndRoles (N4): six new tables right after PropertyAddressAndClosedAreas, and the six seeded roles.
// Every existing table, column, index, foreign key and row stays as it was.
[TestFixture]
public class WorkerProfilesAndRolesMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "bc-worker-profiles-migration-tests";

    protected override string MigrationName => "WorkerProfilesAndRoles";

    private const string PreviousMigrationName = "PropertyAddressAndClosedAreas";

    private static readonly string[] NewTables =
    {
        "WorkerProfiles", "WorkerProfileVersions", "WorkerRoles", "WorkerRoleVersions",
        "WorkerGroupSettings", "WorkerGroupSettingVersions"
    };

    private static readonly string[] TablesWithRows = { "PropertyWorkers", "LederAssignments" };

    // Key, Name, SortOrder, IsLeader of the six X5 roles, in SortOrder.
    private static readonly string[] SeededRoles =
    {
        "owner|Ejer|1|1",
        "production-manager|Produktionschef|2|1",
        "operations-manager|Driftsleder|3|1",
        "section-manager|Afsnitsleder|4|1",
        "employee|Medarbejder|5|0",
        "apprentice|Elev/medhjælper|6|0"
    };

    private static bool IsNewTable(string row) =>
        NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_IsRightAfterPropertyAddressAndClosedAreas()
    {
        Assert.That(_previousMigration, Does.EndWith("_" + PreviousMigrationName));
    }

    [Test]
    public void Migration_Up_HasOnlyCreateTableCreateIndexAndTheSeed()
    {
        var assembly = _dbContext.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations[_migrationUnderTest], _dbContext.Database.ProviderName);

        var operations = migration.UpOperations;

        Assert.That(operations.Where(o => o is not CreateTableOperation and not CreateIndexOperation
                and not SqlOperation)
            .Select(o => o.GetType().Name), Is.Empty);
        Assert.That(operations.OfType<CreateTableOperation>().Select(o => o.Name), Is.EquivalentTo(NewTables));
        Assert.That(operations.OfType<CreateIndexOperation>().Select(o => o.Table).Distinct(), Is.SubsetOf(NewTables));
        Assert.That(operations.OfType<SqlOperation>().Select(o => o.Sql).ToList(),
            Has.Count.EqualTo(2).And.All.Contains("INSERT INTO `WorkerRole"));
    }

    [Test]
    public void Migration_OnDatabaseWithExistingRows_KeepsThem()
    {
        InsertExistingRows();
        var before = TablesWithRows.ToDictionary(t => t, Dump);
        Assert.That(before.Values.Select(rows => rows.Count), Is.All.EqualTo(1));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var table in TablesWithRows)
            {
                Assert.That(Dump(table), Is.EqualTo(before[table]), table);
            }
        });
    }

    [Test]
    public void Migration_SeedsTheSixRoles_WithAVersionRowEach()
    {
        MigrateTo(_migrationUnderTest);

        var roles = Strings(
            "SELECT CONCAT_WS('|', `Key`, `Name`, `SortOrder`, `IsLeader`) FROM `WorkerRoles` ORDER BY `SortOrder`");
        var states = Strings("SELECT DISTINCT CONCAT_WS('|', `WorkflowState`, `Version`) FROM `WorkerRoles`");
        var versions = Strings(
            "SELECT CONCAT_WS('|', v.`Key`, v.`Name`, v.`SortOrder`, v.`IsLeader`, v.`WorkflowState`, v.`Version`) " +
            "FROM `WorkerRoleVersions` v JOIN `WorkerRoles` r ON r.`Id` = v.`WorkerRoleId` ORDER BY r.`SortOrder`");

        Assert.Multiple(() =>
        {
            Assert.That(roles, Is.EqualTo(SeededRoles));
            Assert.That(roles, Has.None.Contains("Teamleder"));
            Assert.That(states, Is.EqualTo(new[] { "created|1" }));
            Assert.That(versions, Is.EqualTo(SeededRoles.Select(r => r + "|created|1")));
        });
    }

    [Test]
    public void Migration_LeavesExistingTablesUnchanged()
    {
        var before = SchemaFingerprint();
        Assert.That(before.Where(IsNewTable), Is.Empty, "the new tables do not exist before the migration");

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows of existing tables that changed or disappeared");
            Assert.That(after.Except(before).Where(row => !IsNewTable(row)), Is.Empty,
                "rows added to existing tables");
            Assert.That(after.Where(IsNewTable).Select(row => row.Split('|')[0]).Distinct(),
                Is.EquivalentTo(NewTables));
        });
    }

    [Test]
    public void NewTables_HaveTheKeysAndColumnTypesOfTheSpec()
    {
        MigrateTo(_migrationUnderTest);

        var rows = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|SiteId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|RoleId|int(11)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|HireDate|date|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|ReferencePeriodMonths|int(11)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|ResignReason|smallint(6)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|ResignReasonText|longtext|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|Initials|varchar(3)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|col|PhotoKey|longtext|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|idx|IX_WorkerProfiles_SiteId|0|1|SiteId"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|idx|IX_WorkerProfiles_Initials|0|1|Initials"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfiles|fk|FK_WorkerProfiles_WorkerRoles_RoleId|WorkerRoles|RESTRICT"));
            Assert.That(rows, Has.Some.StartsWith("WorkerProfileVersions|col|WorkerProfileId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerRoles|col|Key|varchar(50)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerRoles|col|Name|varchar(250)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerRoles|col|IsLeader|tinyint(1)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerRoles|idx|IX_WorkerRoles_Key|0|1|Key"));
            Assert.That(rows, Has.Some.StartsWith("WorkerRoleVersions|col|WorkerRoleId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerGroupSettings|col|TagId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerGroupSettings|col|Description|longtext|YES|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerGroupSettings|col|Kind|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("WorkerGroupSettings|idx|IX_WorkerGroupSettings_TagId|0|1|TagId"));
            Assert.That(rows, Has.Some.StartsWith("WorkerGroupSettingVersions|col|WorkerGroupSettingId|int(11)|NO|"));
            Assert.That(rows.Where(r => IsNewTable(r) && r.Contains("Versions|fk|")), Is.Empty,
                "the new version tables have no foreign keys");
        });
    }

    [Test]
    public void Down_RemovesTheNewTables_AndNothingElse()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();

        MigrateTo(_previousMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));

        MigrateTo(_migrationUnderTest);
        Assert.Multiple(() =>
        {
            Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
            Assert.That(Scalar("SELECT COUNT(*) FROM `WorkerRoles`"), Is.EqualTo(6L));
        });
    }

    // Every column of every row, in column order, as text: a changed value or a lost row shows.
    private List<string> Dump(string table)
    {
        var columns = Strings(
            "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + table + "' ORDER BY ORDINAL_POSITION");
        var row = string.Join(", ", columns.Select(c => "COALESCE(CAST(`" + c + "` AS CHAR), '<null>')"));
        return Strings("SELECT CONCAT_WS('|', " + row + ") FROM `" + table + "` ORDER BY `Id`");
    }

    // One connection, FK checks off so the rows need no parents, and a relaxed sql_mode so omitted NOT NULL columns
    // take implicit defaults. Both settings are put back afterwards.
    private void InsertExistingRows()
    {
        _dbContext.Database.OpenConnection();
        try
        {
            var previousSqlMode = (string)Scalar("SELECT @@SESSION.sql_mode");
            try
            {
                _dbContext.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 0");
                _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = ''");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `PropertyWorkers` (`Id`, `PropertyId`, `WorkerId`, `CreatedAt`, `UpdatedAt`, " +
                    "`WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
                    "VALUES (1, 1, 42, '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `LederAssignments` (`Id`, `SiteId`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, " +
                    "`CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
                    "VALUES (1, 42, '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
            }
            finally
            {
                try
                {
                    _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = '" + previousSqlMode + "'");
                }
                finally
                {
                    _dbContext.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 1");
                }
            }
        }
        finally
        {
            _dbContext.Database.CloseConnection();
        }
    }
}

#pragma warning restore EF1002, EF1003
