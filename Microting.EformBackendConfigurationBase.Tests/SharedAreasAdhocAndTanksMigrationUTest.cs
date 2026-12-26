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

// SharedAreasAdhocAndTanks (6c): six new tables right after SharedAreasKemi, links from Adhoc areas and tank area rules
// to shared areas, and the switch's runs. Every existing table, column, index, foreign key and row stays as it was.
[TestFixture]
public class SharedAreasAdhocAndTanksMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "bc-shared-areas-adhoc-tanks-migration-tests";

    protected override string MigrationName => "SharedAreasAdhocAndTanks";

    private const string PreviousMigrationName = "SharedAreasKemi";

    private static readonly string[] NewTables =
    {
        "AdhocAreaPlaces", "AdhocAreaPlaceVersions", "AreaRulePlaces", "AreaRulePlaceVersions",
        "SharedAreaSwitchRuns", "SharedAreaSwitchRunVersions"
    };

    private static readonly string[] TablesWithRows = { "AdhocAreas", "AreaRules", "PropertyLocations" };

    private static bool IsNewTable(string row) =>
        NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_IsRightAfterSharedAreasKemi()
    {
        Assert.That(_previousMigration, Does.EndWith("_" + PreviousMigrationName));
    }

    [Test]
    public void Migration_Up_HasOnlyCreateTableAndCreateIndex()
    {
        var assembly = _dbContext.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations[_migrationUnderTest], _dbContext.Database.ProviderName);

        var operations = migration.UpOperations;

        Assert.That(operations.Where(o => o is not CreateTableOperation and not CreateIndexOperation)
            .Select(o => o.GetType().Name), Is.Empty);
        Assert.That(operations.OfType<CreateTableOperation>().Select(o => o.Name), Is.EquivalentTo(NewTables));
        Assert.That(operations.OfType<CreateIndexOperation>().Select(o => o.Table).Distinct(), Is.SubsetOf(NewTables));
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

            foreach (var table in NewTables)
            {
                Assert.That(Scalar("SELECT COUNT(*) FROM `" + table + "`"), Is.EqualTo(0L), table + " starts empty");
            }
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
            Assert.That(rows, Has.Some.StartsWith("AdhocAreaPlaces|col|AdhocAreaId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AdhocAreaPlaces|col|PropertyLocationId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AdhocAreaPlaces|idx|IX_AdhocAreaPlaces_AdhocAreaId|0|1|AdhocAreaId"));
            Assert.That(rows, Has.Some.StartsWith(
                "AdhocAreaPlaces|idx|IX_AdhocAreaPlaces_PropertyLocationId|0|1|PropertyLocationId"));
            Assert.That(rows, Has.Some.StartsWith(
                "AdhocAreaPlaces|fk|FK_AdhocAreaPlaces_AdhocAreas_AdhocAreaId|AdhocAreas|RESTRICT"));
            Assert.That(rows, Has.Some.StartsWith(
                "AdhocAreaPlaces|fk|FK_AdhocAreaPlaces_PropertyLocations_PropertyLocationId|PropertyLocations|RESTRICT"));
            Assert.That(rows, Has.Some.StartsWith("AdhocAreaPlaceVersions|col|AdhocAreaPlaceId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AreaRulePlaces|col|AreaRuleId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AreaRulePlaces|idx|IX_AreaRulePlaces_AreaRuleId|0|1|AreaRuleId"));
            Assert.That(rows, Has.Some.StartsWith(
                "AreaRulePlaces|idx|IX_AreaRulePlaces_PropertyLocationId|0|1|PropertyLocationId"));
            Assert.That(rows, Has.Some.StartsWith(
                "AreaRulePlaces|fk|FK_AreaRulePlaces_AreaRules_AreaRuleId|AreaRules|RESTRICT"));
            Assert.That(rows, Has.Some.StartsWith(
                "AreaRulePlaces|fk|FK_AreaRulePlaces_PropertyLocations_PropertyLocationId|PropertyLocations|RESTRICT"));
            Assert.That(rows, Has.Some.StartsWith("AreaRulePlaceVersions|col|AreaRulePlaceId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRuns|col|StartedAt|datetime(6)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRuns|col|FinishedAt|datetime(6)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRuns|col|StartedByUserId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRuns|col|Linked|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRuns|col|Created|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRuns|col|Failed|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRuns|col|ErrorText|longtext|YES|"));
            Assert.That(rows, Has.Some.StartsWith("SharedAreaSwitchRunVersions|col|SharedAreaSwitchRunId|int(11)|NO|"));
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
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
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
                    "INSERT INTO `AdhocAreas` (`Id`, `PropertyId`, `Name`, `CreatedAt`, `UpdatedAt`, " +
                    "`WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
                    "VALUES (1, 1, 'Værksted', '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `AreaRules` (`Id`, `PropertyId`, `AreaId`, `CreatedAt`, `UpdatedAt`, " +
                    "`WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
                    "VALUES (1, 1, 3, '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `PropertyLocations` (`Id`, `PropertyId`, `Kind`, `Name`, `SortOrder`, `CreatedAt`, " +
                    "`UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
                    "VALUES (1, 1, 3, 'Gyllebeholder 1', 1024, '2026-03-01 06:00:00', '2026-03-01 06:00:00', " +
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
