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

// EgenkontrolRuns (Compliance (ny) E2): the new ControlRolloutTemplates table (and its versions) right after
// WorkerFunctionChoices, and three nullable columns on compliance-only tables and their version twins:
// ControlTaskLinks.PlannedStartDate, ControlRolloutProperties.SeenRunNumber and ControlSetTemplates.AddedInVersion.
// Every other table, column, index, foreign key and row stays as it was.
[TestFixture]
public class EgenkontrolRunsMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "bc-egenkontrol-runs-migration-tests";

    protected override string MigrationName => "EgenkontrolRuns";

    private const string PreviousMigrationName = "WorkerFunctionChoices";

    private static readonly string[] NewTables = { "ControlRolloutTemplates", "ControlRolloutTemplateVersions" };

    // Table → its new column; each version twin is listed too.
    private static readonly Dictionary<string, string> NewColumns = new()
    {
        ["ControlTaskLinks"] = "PlannedStartDate",
        ["ControlTaskLinkVersions"] = "PlannedStartDate",
        ["ControlRolloutProperties"] = "SeenRunNumber",
        ["ControlRolloutPropertyVersions"] = "SeenRunNumber",
        ["ControlSetTemplates"] = "AddedInVersion",
        ["ControlSetTemplateVersions"] = "AddedInVersion"
    };

    private static bool IsNewTable(string row) =>
        NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    private static bool IsNewColumn(string row) =>
        NewColumns.Any(c => row.StartsWith(c.Key + "|col|" + c.Value + "|", StringComparison.Ordinal));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_IsRightAfterWorkerFunctionChoices()
    {
        Assert.That(_previousMigration, Does.EndWith("_" + PreviousMigrationName));
    }

    [Test]
    public void Migration_Up_HasOnlyNewTablesNullableColumnsAndIndexes()
    {
        var assembly = _dbContext.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations[_migrationUnderTest], _dbContext.Database.ProviderName);

        var operations = migration.UpOperations;
        var added = operations.OfType<AddColumnOperation>().ToList();

        Assert.Multiple(() =>
        {
            Assert.That(operations
                .Where(o => o is not CreateTableOperation and not CreateIndexOperation and not AddColumnOperation)
                .Select(o => o.GetType().Name), Is.Empty);
            Assert.That(operations.OfType<CreateTableOperation>().Select(o => o.Name), Is.EquivalentTo(NewTables));
            Assert.That(added.Select(o => o.Table + "." + o.Name),
                Is.EquivalentTo(NewColumns.Select(c => c.Key + "." + c.Value)));
            Assert.That(added.Select(o => o.IsNullable), Is.All.True);
            Assert.That(operations.OfType<CreateIndexOperation>().Select(o => o.Table).Distinct(),
                Is.SubsetOf(NewTables));
        });
    }

    [Test]
    public void Migration_OnDatabaseWithExistingRows_KeepsThemWithTheNewColumnsNull()
    {
        InsertExistingRows();
        var before = NewColumns.Keys.ToDictionary(t => t, t => Dump(t));
        Assert.That(before.Values.Select(rows => rows.Count), Is.All.EqualTo(1));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var (table, column) in NewColumns)
            {
                Assert.That(Dump(table, exceptColumn: column), Is.EqualTo(before[table]), table);
                Assert.That(Scalar("SELECT COUNT(*) FROM `" + table + "` WHERE `" + column + "` IS NULL"),
                    Is.EqualTo(1L), table + ": an existing row has no " + column);
            }

            foreach (var table in NewTables)
            {
                Assert.That(Scalar("SELECT COUNT(*) FROM `" + table + "`"), Is.EqualTo(0L), table + " starts empty");
            }
        });
    }

    [Test]
    public void Migration_LeavesExistingTablesUnchanged_ButTheNewColumns()
    {
        var before = SchemaFingerprint();
        Assert.That(before.Where(IsNewTable), Is.Empty, "the new tables do not exist before the migration");

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows of existing tables that changed or disappeared");
            Assert.That(after.Except(before).Where(row => !IsNewTable(row) && !IsNewColumn(row)), Is.Empty,
                "rows added to existing tables");
            Assert.That(after.Count(IsNewColumn), Is.EqualTo(NewColumns.Count));
            Assert.That(after.Where(IsNewTable).Select(row => row.Split('|')[0]).Distinct(),
                Is.EquivalentTo(NewTables));
        });
    }

    [Test]
    public void NewSchema_HasTheKeysAndColumnTypesOfTheSpec()
    {
        MigrateTo(_migrationUnderTest);

        var rows = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutTemplates|col|ControlRolloutId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutTemplates|col|ControlSetTemplateId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutTemplates|col|StartDate|date|YES|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutTemplates|col|WorkerTagId|int(11)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutTemplates|col|ControlTemplateId|int(11)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutTemplates|col|NoTemplate|tinyint(1)|NO|"));
            Assert.That(rows, Has.Some.StartsWith(
                "ControlRolloutTemplates|idx|UX_ControlRolloutTemplates_Rollout_SetTemplate|0|1|ControlRolloutId"));
            Assert.That(rows, Has.Some.StartsWith(
                "ControlRolloutTemplates|idx|UX_ControlRolloutTemplates_Rollout_SetTemplate|0|2|ControlSetTemplateId"));
            Assert.That(rows, Has.Some.StartsWith(
                "ControlRolloutTemplates|fk|FK_ControlRolloutTemplates_ControlRollouts_ControlRolloutId|ControlRollouts|RESTRICT"));
            Assert.That(rows, Has.Some.Matches<string>(r =>
                r.StartsWith("ControlRolloutTemplates|fk|FK_ControlRolloutTemplates_ControlSetTemplates_", StringComparison.Ordinal)
                && r.EndsWith("|ControlSetTemplates|RESTRICT", StringComparison.Ordinal)));
            Assert.That(rows, Has.Some.StartsWith(
                "ControlRolloutTemplateVersions|col|ControlRolloutTemplateId|int(11)|NO|"));
            Assert.That(rows.Where(r => r.StartsWith("ControlRolloutTemplateVersions|fk|", StringComparison.Ordinal)),
                Is.Empty, "the version table has no foreign keys");

            Assert.That(rows, Has.Some.StartsWith("ControlTaskLinks|col|PlannedStartDate|date|YES|NULL|"));
            Assert.That(rows, Has.Some.StartsWith("ControlTaskLinkVersions|col|PlannedStartDate|date|YES|NULL|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutProperties|col|SeenRunNumber|int(11)|YES|NULL|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRolloutPropertyVersions|col|SeenRunNumber|int(11)|YES|NULL|"));
            Assert.That(rows, Has.Some.StartsWith("ControlSetTemplates|col|AddedInVersion|int(11)|YES|NULL|"));
            Assert.That(rows, Has.Some.StartsWith("ControlSetTemplateVersions|col|AddedInVersion|int(11)|YES|NULL|"));
        });
    }

    [Test]
    public void Down_RemovesTheNewSchema_AndNothingElse()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();

        MigrateTo(_previousMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));

        MigrateTo(_migrationUnderTest);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    // Every column of every row but exceptColumn, in column order, as text: a changed value or a lost row shows.
    private List<string> Dump(string table, string exceptColumn = null)
    {
        var columns = Strings(
                "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
                "AND table_name = '" + table + "' ORDER BY ORDINAL_POSITION")
            .Where(c => c != exceptColumn);
        var row = string.Join(", ", columns.Select(c => "COALESCE(CAST(`" + c + "` AS CHAR), '<null>')"));
        return Strings("SELECT CONCAT_WS('|', " + row + ") FROM `" + table + "` ORDER BY `Id`");
    }

    // One row in each changed table. One connection, a relaxed sql_mode so omitted NOT NULL columns take implicit
    // defaults, and no foreign key checks (the parents are not the point); both put back afterwards.
    private void InsertExistingRows()
    {
        _dbContext.Database.OpenConnection();
        try
        {
            var previousSqlMode = (string)Scalar("SELECT @@SESSION.sql_mode");
            try
            {
                _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = ''");
                _dbContext.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 0");
                const string pnBase = "'2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1";
                const string pnColumns = "`CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, " +
                                         "`UpdatedByUserId`, `Version`";
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlTaskLinks` (`Id`, `ControlRolloutId`, `PropertyId`, `ControlTemplateId`, " +
                    "`LocationKey`, `Generation`, `AreaRulePlanningId`, `WrittenName`, " + pnColumns +
                    ") VALUES (1, 2, 3, 4, 0, 1, 5, 'Vandsystem', " + pnBase + ")");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlTaskLinkVersions` (`Id`, `ControlTaskLinkId`, `ControlRolloutId`, " +
                    "`PropertyId`, `ControlTemplateId`, `LocationKey`, `Generation`, `AreaRulePlanningId`, " +
                    "`WrittenName`, " + pnColumns + ") VALUES (1, 1, 2, 3, 4, 0, 1, 5, 'Vandsystem', " + pnBase + ")");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlRolloutProperties` (`Id`, `ControlRolloutId`, `PropertyId`, `WorkerTagId`, " +
                    pnColumns + ") VALUES (1, 2, 3, 7, " + pnBase + ")");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlRolloutPropertyVersions` (`Id`, `ControlRolloutPropertyId`, " +
                    "`ControlRolloutId`, `PropertyId`, `WorkerTagId`, " + pnColumns + ") VALUES (1, 1, 2, 3, 7, " +
                    pnBase + ")");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlSetTemplates` (`Id`, `ControlSetId`, `ControlTemplateId`, `SortOrder`, " +
                    "`AppliesTo`, " + pnColumns + ") VALUES (1, 2, 4, 1, 0, " + pnBase + ")");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlSetTemplateVersions` (`Id`, `ControlSetTemplateId`, `ControlSetId`, " +
                    "`ControlTemplateId`, `SortOrder`, `AppliesTo`, " + pnColumns + ") VALUES (1, 1, 2, 4, 1, 0, " +
                    pnBase + ")");
            }
            finally
            {
                _dbContext.Database.ExecuteSqlRaw("SET SESSION FOREIGN_KEY_CHECKS = 1");
                _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = '" + previousSqlMode + "'");
            }
        }
        finally
        {
            _dbContext.Database.CloseConnection();
        }
    }
}

#pragma warning restore EF1002, EF1003
