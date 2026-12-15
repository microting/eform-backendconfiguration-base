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
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literals, table and column names, and the session sql_mode read back from the server.
#pragma warning disable EF1002, EF1003

// AddFieldCycleAndOriginalDate: nullable columns on AreaRulePlannings, its version table, Compliances and its version table.
[TestFixture]
public class FieldCycleMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-field-cycle-migration-tests";

    protected override string MigrationName => "AddFieldCycleAndOriginalDate";

    private static readonly string[] PlanningColumns = { "FieldCycleStartDate", "FieldCycleForStartDate", "FieldCycleShift" };

    private static bool IsNewColumn(string row) =>
        (new[] { "AreaRulePlannings", "AreaRulesPlanningVersions" }
            .Any(t => PlanningColumns.Any(c => row.StartsWith(t + "|col|" + c + "|", StringComparison.Ordinal)))) ||
        (new[] { "Compliances", "ComplianceVersions" }
            .Any(t => row.StartsWith(t + "|col|OriginalDate|", StringComparison.Ordinal)));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_FromPreviousMigration_AddsOnlyTheEightColumns()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows that changed or disappeared");
            Assert.That(after.Except(before).Count(IsNewColumn), Is.EqualTo(8));
            Assert.That(after.Except(before).Where(row => !IsNewColumn(row)), Is.Empty, "nothing else is added");
        });
    }

    [Test]
    public void Migration_AddsNullableColumnsOfTheMappedType()
    {
        MigrateTo(_migrationUnderTest);

        foreach (var table in new[] { "AreaRulePlannings", "AreaRulesPlanningVersions" })
        {
            Assert.That(ColumnInfo(table, "FieldCycleStartDate"), Is.EqualTo("datetime(6)|YES"));
            Assert.That(ColumnInfo(table, "FieldCycleForStartDate"), Is.EqualTo("datetime(6)|YES"));
            Assert.That(ColumnInfo(table, "FieldCycleShift"), Is.EqualTo("int(11)|YES"));
        }

        foreach (var table in new[] { "Compliances", "ComplianceVersions" })
        {
            Assert.That(ColumnInfo(table, "OriginalDate"), Is.EqualTo("datetime(6)|YES"));
        }
    }

    [Test]
    public void Migration_OnDatabaseWithExistingRows_KeepsThemAndAddsNullColumns()
    {
        // One row in each of the two tables that already hold data on a live tenant.
        InsertPlanningAndCompliance();
        var planningsBefore = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM `AreaRulePlannings`"));
        var compliancesBefore = Convert.ToInt32(Scalar("SELECT COUNT(*) FROM `Compliances`"));
        Assert.That(planningsBefore, Is.EqualTo(1));
        Assert.That(compliancesBefore, Is.EqualTo(1));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            Assert.That(Scalar("SELECT COUNT(*) FROM `AreaRulePlannings`"), Is.EqualTo(1L));
            Assert.That(Scalar("SELECT COUNT(*) FROM `Compliances`"), Is.EqualTo(1L));
            Assert.That(Scalar(
                "SELECT COUNT(*) FROM `AreaRulePlannings` WHERE `FieldCycleStartDate` IS NULL " +
                "AND `FieldCycleForStartDate` IS NULL AND `FieldCycleShift` IS NULL"), Is.EqualTo(1L));
            Assert.That(Scalar("SELECT COUNT(*) FROM `Compliances` WHERE `OriginalDate` IS NULL"), Is.EqualTo(1L));
            Assert.That(Scalar("SELECT `Deadline` FROM `Compliances`"), Is.EqualTo(new DateTime(2026, 3, 10)));
        });
    }

    [Test]
    public void Down_RemovesTheColumns_AndNothingElse()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();

        MigrateTo(_previousMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));

        MigrateTo(_migrationUnderTest);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    private string ColumnInfo(string table, string column) =>
        Strings("SELECT CONCAT(COLUMN_TYPE, '|', IS_NULLABLE) FROM information_schema.COLUMNS " +
                "WHERE table_schema = DATABASE() AND table_name = '" + table + "' AND column_name = '" + column + "'")
            .Single();

    // OpenConnection keeps the session settings on one connection. FK checks are off so the rows need no
    // parent rows. sql_mode is relaxed so omitted NOT NULL columns take implicit defaults instead of failing
    // in strict mode. Both settings are put back afterwards.
    private void InsertPlanningAndCompliance()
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
                    "INSERT INTO `Compliances` (`Id`, `ItemName`, `AreaId`, `AreaName`, `PlanningId`, `PropertyId`, `Deadline`, " +
                    "`StartDate`, `MicrotingSdkCaseId`, `MicrotingSdkeFormId`, `PlanningCaseSiteId`, `CheckListSiteId`, " +
                    "`MovedToExpiredFolder`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
                    "VALUES (1, 'Task', 1, 'Area', 1, 1, '2026-03-10 00:00:00', '2026-03-01 00:00:00', 1, 1, 1, 1, 0, " +
                    "UTC_TIMESTAMP(), UTC_TIMESTAMP(), 'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `AreaRulePlannings` (`Id`, `AreaRuleId`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, " +
                    "`CreatedByUserId`, `UpdatedByUserId`, `Version`) VALUES (1, 1, UTC_TIMESTAMP(), UTC_TIMESTAMP(), 'created', 1, 1, 1)");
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
