/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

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

// AddSharedCalendarLinks and AddSharedCalendarSets: only new tables, in plan order right after
// AddControlOfficeRegistrations. No existing tenant may see a change, so every existing table, its columns, indexes,
// foreign keys and rows stay exactly as they were across both. The fixture starts before AddSharedCalendarLinks and
// moves to AddSharedCalendarSets.
[TestFixture]
public class SharedCalendarMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-shared-calendar-migration-tests";

    protected override string MigrationName => "AddSharedCalendarLinks";

    private const string LastMigrationName = "AddSharedCalendarSets";

    private const string PreviousMigrationName = "AddControlOfficeRegistrations";

    private static readonly Dictionary<string, string[]> NewTablesByMigration = new()
    {
        ["AddSharedCalendarLinks"] = new[] { "SharedCalendarLinks", "SharedCalendarLinkVersions" },
        ["AddSharedCalendarSets"] = new[] { "SharedCalendarSets", "SharedCalendarSetVersions" }
    };

    private static readonly string[] NewTables = NewTablesByMigration.Values.SelectMany(t => t).ToArray();

    private static readonly string[] TablesWithRows = { "Properties", "ControlSets", "ControlOfficeRegistrations" };

    private static bool IsNewTable(string row) =>
        NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    private string LastMigration =>
        _dbContext.Database.GetMigrations().Single(m => m.EndsWith("_" + LastMigrationName, StringComparison.Ordinal));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migrations_AreConsecutiveInPlanOrder_AfterOfficeRegistrations()
    {
        var all = _dbContext.Database.GetMigrations().ToList();
        var start = all.IndexOf(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            Assert.That(_previousMigration, Does.EndWith("_" + PreviousMigrationName));
            Assert.That(all.Skip(start).Take(NewTablesByMigration.Count).Select(m => m[(m.IndexOf('_') + 1)..]),
                Is.EqualTo(NewTablesByMigration.Keys));
        });
    }

    [Test]
    public void Migrations_OnDatabaseWithExistingRows_KeepThem()
    {
        InsertExistingRows();
        var before = TablesWithRows.ToDictionary(t => t, Dump);
        Assert.That(before.Values.Select(rows => rows.Count), Is.All.EqualTo(1));

        MigrateTo(LastMigration);

        Assert.Multiple(() =>
        {
            foreach (var table in TablesWithRows)
            {
                Assert.That(Dump(table), Is.EqualTo(before[table]), table);
            }
        });
    }

    [Test]
    public void Migrations_LeaveExistingTablesUnchanged()
    {
        var before = SchemaFingerprint();
        Assert.That(before.Where(IsNewTable), Is.Empty, "the new tables do not exist before the migrations");

        MigrateTo(LastMigration);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows of existing tables that changed or disappeared");
            Assert.That(after.Except(before).Where(row => !IsNewTable(row)), Is.Empty, "rows added to existing tables");
            Assert.That(after.Where(IsNewTable).Select(row => row.Split('|')[0]).Distinct(),
                Is.EquivalentTo(NewTables));
        });
    }

    [TestCase("AddSharedCalendarLinks")]
    [TestCase("AddSharedCalendarSets")]
    public void Migrations_Up_HaveOnlyCreateTableAndCreateIndex(string name)
    {
        var assembly = _dbContext.GetService<IMigrationsAssembly>();
        var id = assembly.Migrations.Keys.Single(m => m.EndsWith("_" + name, StringComparison.Ordinal));
        var migration = assembly.CreateMigration(assembly.Migrations[id], _dbContext.Database.ProviderName);

        var operations = migration.UpOperations;

        Assert.That(operations, Is.Not.Empty);
        Assert.That(operations.Where(o => o is not CreateTableOperation and not CreateIndexOperation)
            .Select(o => o.GetType().Name), Is.Empty);
        Assert.That(operations.OfType<CreateTableOperation>().Select(o => o.Name),
            Is.EquivalentTo(NewTablesByMigration[name]));
        Assert.That(operations.OfType<CreateIndexOperation>().Select(o => o.Table).Distinct(),
            Is.SubsetOf(NewTablesByMigration[name]));
    }

    [Test]
    public void NewTables_HaveTheKeysAndColumnTypesOfTheSpec()
    {
        MigrateTo(LastMigration);

        var rows = SchemaFingerprint().Where(IsNewTable).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|idx|UX_SharedCalendarLinks_Code|0|1|Code"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|idx|IX_SharedCalendarLinks_PropertyId|1|1|PropertyId"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|col|Code|varchar(64)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|col|LanguageId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|col|CreatedByUserId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|col|ExpiresAt|date|YES|"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|col|RevokedAt|datetime(6)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarLinks|col|RevokedByUserId|int(11)|YES|"));
            Assert.That(rows.Where(r => r.StartsWith("SharedCalendarLinkVersions|idx|UX_", StringComparison.Ordinal)),
                Is.Empty, "the version table keeps every code");
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarSets|idx|UX_SharedCalendarSets_Property_Set|0|1|PropertyId"));
            Assert.That(rows, Has.Some.StartsWith("SharedCalendarSets|idx|UX_SharedCalendarSets_Property_Set|0|2|ControlSetId"));
            Assert.That(rows.Where(r => r.StartsWith("SharedCalendarSetVersions|idx|UX_", StringComparison.Ordinal)),
                Is.Empty, "the version table keeps every row");
            Assert.That(rows.Where(r => r.Contains("|fk|")), Is.Empty, "every id is a loose key");
        });
    }

    [Test]
    public void Down_RemovesTheNewTables_AndNothingElse()
    {
        var before = SchemaFingerprint();
        MigrateTo(LastMigration);
        var migrated = SchemaFingerprint();

        MigrateTo(_previousMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));

        MigrateTo(LastMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    // Every column of every row, in column order, as text: a changed value, a changed default read back or a
    // lost row shows.
    private List<string> Dump(string table)
    {
        var columns = Strings(
            "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + table + "' ORDER BY ORDINAL_POSITION");
        var row = string.Join(", ", columns.Select(c => "COALESCE(CAST(`" + c + "` AS CHAR), '<null>')"));
        return Strings("SELECT CONCAT_WS('|', " + row + ") FROM `" + table + "` ORDER BY `Id`");
    }

    // As ControlStatusMigrationUTest: one connection, FK checks off so the rows need no parents, and a relaxed
    // sql_mode so omitted NOT NULL columns take implicit defaults. Both settings are put back afterwards.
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
                    "INSERT INTO `Properties` (`Id`, `Name`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, " +
                    "`UpdatedByUserId`, `Version`) VALUES (1, 'Gården', '2026-03-01 06:00:00', '2026-03-01 06:00:00', " +
                    "'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlSets` (`Id`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, " +
                    "`UpdatedByUserId`, `Version`) VALUES (1, '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlOfficeRegistrations` (`Id`, `MicrotingSdkCaseId`, `RegisteredByUserId`, " +
                    "`RegisteredByName`, `RegisteredAt`, `Note`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, " +
                    "`CreatedByUserId`, `UpdatedByUserId`, `Version`) VALUES (1, 42, 7, 'Anne Kontor', " +
                    "'2026-03-01 09:30:00', 'Udført på papir', '2026-03-01 06:00:00', '2026-03-01 06:00:00', " +
                    "'created', 1, 1, 1)");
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
