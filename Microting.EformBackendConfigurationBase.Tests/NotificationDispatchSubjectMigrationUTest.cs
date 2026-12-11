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

// The raw SQL below concatenates only literals, table names and migration ids.
#pragma warning disable EF1002, EF1003

// AddNotificationDispatchSubject: four nullable columns at the end of NotificationDispatches, guarded.
[TestFixture]
public class NotificationDispatchSubjectMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-notification-dispatch-subject-migration-tests";

    protected override string MigrationName => "AddNotificationDispatchSubject";

    private static readonly string[] NewColumns = { "Title", "Body", "SubjectType", "SubjectId" };

    private static bool IsNewColumn(string row) =>
        NewColumns.Any(c => row.StartsWith("NotificationDispatches|col|" + c + "|", StringComparison.Ordinal));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_FromPreviousMigration_AddsOnlyTheFourColumns()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows that changed or disappeared");
            Assert.That(after.Except(before).Count(IsNewColumn), Is.EqualTo(4));
            Assert.That(after.Except(before).Where(row => !IsNewColumn(row)), Is.Empty, "nothing else is added");
        });
    }

    [Test]
    public void Migration_RerunAfterPartialApplication_IsANoOp()
    {
        // A pod that applied the ALTER, or a second process that migrated first, before EF recorded it here.
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();
        _dbContext.Database.ExecuteSqlRaw("ALTER TABLE `NotificationDispatches` DROP COLUMN `SubjectId`");
        _dbContext.Database.ExecuteSqlRaw(
            "DELETE FROM `__EFMigrationsHistory` WHERE `MigrationId` = '" + _migrationUnderTest + "'");

        Assert.That(() => MigrateTo(_migrationUnderTest), Throws.Nothing);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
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

    [Test]
    public void OldBuild_DispatchInsert_UnawareOfTheColumns_StillWorks()
    {
        MigrateTo(_migrationUnderTest);

        // The INSERT an 11.0.8 build issues: it names only the columns it knows.
        Assert.That(() => _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `NotificationDispatches` (`DispatchedAtUtc`, `Kind`, `Sender`, `AppId`, `SdkSiteId`, " +
            "`TaskNotificationId`, `PropertyId`, `AreaRulePlanningId`, `PlanDayKey`, `PlannedStartUtc`, " +
            "`DeviceCount`, `SuccessCount`, `FailureCount`, `PrunedCount`, `ErrorCode`) VALUES " +
            "('2026-12-11 08:00:00', 5, 2, 'adhoc', 1, NULL, 1, NULL, NULL, NULL, 1, 1, 0, 0, NULL)"),
            Throws.Nothing);
        Assert.That(Convert.ToInt32(Scalar(
            "SELECT COUNT(*) FROM `NotificationDispatches` WHERE `Title` IS NULL AND `SubjectId` IS NULL")), Is.EqualTo(1));
    }

    // The SQL is hand-written (guarded), so pin that it creates what the model maps.
    [TestCase("Title", "varchar(255)")]
    [TestCase("Body", "varchar(500)")]
    [TestCase("SubjectType", "tinyint(3) unsigned")]
    [TestCase("SubjectId", "int(11)")]
    public void Migration_CreatesTheTypeTheModelMaps(string column, string expectedType)
    {
        MigrateTo(_migrationUnderTest);

        var where = "WHERE table_schema = DATABASE() AND table_name = 'NotificationDispatches' AND column_name = '" +
                    column + "'";
        Assert.That(Scalar("SELECT COLUMN_TYPE FROM information_schema.COLUMNS " + where), Is.EqualTo(expectedType));
        Assert.That(Scalar("SELECT IS_NULLABLE FROM information_schema.COLUMNS " + where), Is.EqualTo("YES"));
    }

    [Test]
    public void Migration_CreatesUtf8mb4Text()
    {
        MigrateTo(_migrationUnderTest);

        Assert.That(Strings(
            "SELECT DISTINCT CHARACTER_SET_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = 'NotificationDispatches' AND CHARACTER_SET_NAME IS NOT NULL"), Is.EqualTo(new[] { "utf8mb4" }));
    }
}
