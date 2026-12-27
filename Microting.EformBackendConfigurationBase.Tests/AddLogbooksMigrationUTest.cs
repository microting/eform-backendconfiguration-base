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

// AddLogbooks (Compliance (ny) L2, base release C): four new tables right after AdhocTaskPlaces, and one nullable
// column with an index on ControlRuleHits (and the column on ControlRuleHitVersions). Every other table, column,
// index, foreign key and row stays as it was.
[TestFixture]
public class AddLogbooksMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "bc-add-logbooks-migration-tests";

    protected override string MigrationName => "AddLogbooks";

    private const string PreviousMigrationName = "AdhocTaskPlaces";

    private static readonly string[] NewTables =
    {
        "LogbookPlacements", "LogbookPlacementVersions", "LogbookEntries", "LogbookEntryVersions"
    };

    private static readonly string[] HitTables = { "ControlRuleHits", "ControlRuleHitVersions" };

    private static bool IsNewTable(string row) =>
        NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    // The new column on a hit table, or the new index on ControlRuleHits.
    private static bool IsNewHitSchema(string row) =>
        HitTables.Any(t => row.StartsWith(t + "|col|LogbookEntryId|", StringComparison.Ordinal))
        || row.StartsWith("ControlRuleHits|idx|IX_ControlRuleHits_LogbookEntryId|", StringComparison.Ordinal);

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_IsRightAfterAdhocTaskPlaces()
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
                Is.EquivalentTo(HitTables.Select(t => t + ".LogbookEntryId")));
            Assert.That(added.Select(o => o.IsNullable), Is.All.True);
            Assert.That(operations.OfType<CreateIndexOperation>().Select(o => o.Table).Distinct(),
                Is.SubsetOf(NewTables.Append("ControlRuleHits")));
        });
    }

    [Test]
    public void Migration_OnDatabaseWithExistingRows_KeepsThem()
    {
        InsertExistingHit();
        var before = HitTables.ToDictionary(t => t, t => Dump(t));
        Assert.That(before.Values.Select(rows => rows.Count), Is.All.EqualTo(1));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var table in HitTables)
            {
                Assert.That(Dump(table, exceptColumn: "LogbookEntryId"), Is.EqualTo(before[table]), table);
                Assert.That(Scalar("SELECT COUNT(*) FROM `" + table + "` WHERE `LogbookEntryId` IS NULL"),
                    Is.EqualTo(1L), table + ": an existing hit has no logbook entry");
            }

            foreach (var table in NewTables)
            {
                Assert.That(Scalar("SELECT COUNT(*) FROM `" + table + "`"), Is.EqualTo(0L), table + " starts empty");
            }
        });
    }

    [Test]
    public void Migration_LeavesExistingTablesUnchanged_ButTheNewHitColumn()
    {
        var before = SchemaFingerprint();
        Assert.That(before.Where(IsNewTable), Is.Empty, "the new tables do not exist before the migration");

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows of existing tables that changed or disappeared");
            Assert.That(after.Except(before).Where(row => !IsNewTable(row) && !IsNewHitSchema(row)), Is.Empty,
                "rows added to existing tables");
            Assert.That(after.Count(IsNewHitSchema), Is.EqualTo(3),
                "LogbookEntryId on both hit tables and its index on ControlRuleHits");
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
            Assert.That(rows, Has.Some.StartsWith("LogbookPlacements|col|ControlTemplateId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("LogbookPlacements|col|PropertyId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith(
                "LogbookPlacements|idx|UX_LogbookPlacements_Template_Property|0|1|ControlTemplateId"));
            Assert.That(rows, Has.Some.StartsWith(
                "LogbookPlacements|idx|UX_LogbookPlacements_Template_Property|0|2|PropertyId"));
            Assert.That(rows, Has.Some.StartsWith("LogbookPlacements|idx|IX_LogbookPlacements_PropertyId|1|1|PropertyId"));
            Assert.That(rows, Has.Some.StartsWith("LogbookPlacementVersions|col|LogbookPlacementId|int(11)|NO|"));

            Assert.That(rows, Has.Some.StartsWith("LogbookEntries|col|ClientKey|varchar(64)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("LogbookEntries|col|State|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("LogbookEntries|col|ClientCreatedAt|datetime(6)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("LogbookEntries|col|SubmittedAt|datetime(6)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("LogbookEntries|idx|UX_LogbookEntries_ClientKey|0|1|ClientKey"));
            Assert.That(rows, Has.Some.StartsWith(
                "LogbookEntries|idx|IX_LogbookEntries_PropertyId_SubmittedAt|1|2|SubmittedAt"));
            Assert.That(rows, Has.Some.StartsWith(
                "LogbookEntries|idx|IX_LogbookEntries_ControlTemplateId_SubmittedAt|1|2|SubmittedAt"));
            Assert.That(rows, Has.Some.StartsWith(
                "LogbookEntries|idx|IX_LogbookEntries_MicrotingSdkCaseId|1|1|MicrotingSdkCaseId"));
            Assert.That(rows, Has.Some.StartsWith("LogbookEntryVersions|col|LogbookEntryId|int(11)|NO|"));

            Assert.That(rows, Has.Some.StartsWith("ControlRuleHits|col|LogbookEntryId|int(11)|YES|NULL|"));
            Assert.That(rows, Has.Some.StartsWith("ControlRuleHitVersions|col|LogbookEntryId|int(11)|YES|NULL|"));
            Assert.That(rows, Has.Some.StartsWith(
                "ControlRuleHits|idx|IX_ControlRuleHits_LogbookEntryId|1|1|LogbookEntryId"));
            Assert.That(rows.Where(r => IsNewTable(r) && r.Contains("|fk|")), Is.Empty,
                "every id of the new tables is a loose key");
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

    // One connection and a relaxed sql_mode so omitted NOT NULL columns take implicit defaults; put back afterwards.
    private void InsertExistingHit()
    {
        _dbContext.Database.OpenConnection();
        try
        {
            var previousSqlMode = (string)Scalar("SELECT @@SESSION.sql_mode");
            try
            {
                _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = ''");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlRuleHits` (`Id`, `ControlTaskLinkId`, `PropertyId`, `ComplianceId`, " +
                    "`MicrotingSdkCaseId`, `FieldId`, `FieldRuleId`, `Action`, `Source`, `EvidenceMissing`, " +
                    "`Text`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, " +
                    "`Version`) VALUES (1, 2, 3, 4, 5, 6, 7, 3, 1, 1, 'Mangler foto', '2026-03-01 06:00:00', " +
                    "'2026-03-01 06:00:00', 'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ControlRuleHitVersions` (`Id`, `ControlRuleHitId`, `ControlTaskLinkId`, " +
                    "`PropertyId`, `ComplianceId`, `MicrotingSdkCaseId`, `FieldId`, `FieldRuleId`, `Action`, " +
                    "`Source`, `EvidenceMissing`, `Text`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, " +
                    "`CreatedByUserId`, `UpdatedByUserId`, `Version`) VALUES (1, 1, 2, 3, 4, 5, 6, 7, 3, 1, 1, " +
                    "'Mangler foto', '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
            }
            finally
            {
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
