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
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literals, table names and migration ids.
#pragma warning disable EF1002, EF1003

// AddNotificationSendLog: three new log tables and one TaskNotifications index, additive and guarded.
[TestFixture]
public class NotificationSendLogMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-notification-send-log-migration-tests";

    protected override string MigrationName => "AddNotificationSendLog";

    private const string NewIndex = "TaskNotifications|idx|IX_TaskNotifications_SendAtUtc_State|";

    private static readonly string[] NewTables =
        { "NotificationDispatches", "NotificationDispatchDeviceFailures", "SilentPushDailyCounts" };

    private static bool InNewTable(string row) => NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        // The snapshot was merged by hand (EF 11 tooling would reformat the whole file).
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_OnEmptyDatabase_CreatesTheTablesAndIndexes()
    {
        _dbContext.Database.EnsureDeleted();

        MigrateTo(_migrationUnderTest);

        AssertMigrated(SchemaFingerprint().ToArray());
    }

    [Test]
    public void Migration_FromPreviousMigration_AddsOnlyTheThreeTablesAndTheTaskNotificationsIndex()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        AssertMigrated(after.ToArray());
        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows that changed or disappeared");
            Assert.That(after.Except(before).Where(row => !InNewTable(row)), Is.EquivalentTo(new[]
            {
                NewIndex + "1|1|SendAtUtc",
                NewIndex + "1|2|State"
            }), "outside the new tables, only the TaskNotifications index is added");
        });
    }

    [Test]
    public void Migration_RerunAfterPartialApplication_IsANoOp()
    {
        // A pod that died after the first statements, before EF recorded the migration.
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();
        _dbContext.Database.ExecuteSqlRaw("DROP INDEX `IX_TaskNotifications_SendAtUtc_State` ON `TaskNotifications`");
        _dbContext.Database.ExecuteSqlRaw("DROP TABLE `SilentPushDailyCounts`");
        _dbContext.Database.ExecuteSqlRaw(
            "DELETE FROM `__EFMigrationsHistory` WHERE `MigrationId` = '" + _migrationUnderTest + "'");

        Assert.That(() => MigrateTo(_migrationUnderTest), Throws.Nothing);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    [Test]
    public void Down_RemovesTheTablesAndIndex_AndNothingElse()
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
    public void OldBuild_TaskNotificationsInsert_UnawareOfTheIndex_StillWorks()
    {
        MigrateTo(_migrationUnderTest);

        // The INSERT an 11.0.6 build issues: it knows nothing of the new index or tables.
        Assert.That(() => _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `TaskNotifications` (`SdkSiteId`, `PropertyId`, `AreaRulePlanningId`, `PlanDayKey`, `Kind`, " +
            "`PlannedStartUtc`, `SendAtUtc`, `Title`, `Body`, `State`, `Attempts`, `NextAttemptAtUtc`, " +
            "`CreatedAtUtc`, `UpdatedAtUtc`) VALUES (1, 1, 1, '2026-12-10', 'task_due', '2026-12-10 08:00:00', " +
            "'2026-12-10 07:45:00', 't', 'b', 1, 0, '2026-12-10 07:45:00', '2026-12-10 07:00:00', '2026-12-10 07:00:00')"),
            Throws.Nothing);
        Assert.That(Convert.ToInt32(Scalar("SELECT COUNT(*) FROM `TaskNotifications`")), Is.EqualTo(1));
    }

    // The SQL is hand-written (guarded), so pin that it creates what the model maps.
    [TestCase("NotificationDispatches", "Id", "bigint(20)", "NO")]
    [TestCase("NotificationDispatches", "DispatchedAtUtc", "datetime(6)", "NO")]
    [TestCase("NotificationDispatches", "Kind", "tinyint(3) unsigned", "NO")]
    [TestCase("NotificationDispatches", "Sender", "tinyint(3) unsigned", "NO")]
    [TestCase("NotificationDispatches", "AppId", "varchar(32)", "NO")]
    [TestCase("NotificationDispatches", "SdkSiteId", "int(11)", "NO")]
    [TestCase("NotificationDispatches", "TaskNotificationId", "bigint(20)", "YES")]
    [TestCase("NotificationDispatches", "PropertyId", "int(11)", "YES")]
    [TestCase("NotificationDispatches", "AreaRulePlanningId", "int(11)", "YES")]
    [TestCase("NotificationDispatches", "PlanDayKey", "varchar(10)", "YES")]
    [TestCase("NotificationDispatches", "PlannedStartUtc", "datetime(6)", "YES")]
    [TestCase("NotificationDispatches", "DeviceCount", "int(11)", "NO")]
    [TestCase("NotificationDispatches", "PrunedCount", "int(11)", "NO")]
    [TestCase("NotificationDispatches", "ErrorCode", "varchar(64)", "YES")]
    [TestCase("NotificationDispatchDeviceFailures", "Id", "bigint(20)", "NO")]
    [TestCase("NotificationDispatchDeviceFailures", "NotificationDispatchId", "bigint(20)", "NO")]
    [TestCase("NotificationDispatchDeviceFailures", "DeviceTokenId", "int(11)", "NO")]
    [TestCase("NotificationDispatchDeviceFailures", "Platform", "varchar(50)", "YES")]
    [TestCase("NotificationDispatchDeviceFailures", "AppVersion", "varchar(32)", "YES")]
    [TestCase("NotificationDispatchDeviceFailures", "DeviceModel", "varchar(128)", "YES")]
    [TestCase("NotificationDispatchDeviceFailures", "OsVersion", "varchar(64)", "YES")]
    [TestCase("NotificationDispatchDeviceFailures", "ErrorCode", "varchar(64)", "NO")]
    [TestCase("NotificationDispatchDeviceFailures", "Pruned", "tinyint(1)", "NO")]
    [TestCase("SilentPushDailyCounts", "Id", "bigint(20)", "NO")]
    [TestCase("SilentPushDailyCounts", "DayUtc", "date", "NO")]
    [TestCase("SilentPushDailyCounts", "Kind", "tinyint(3) unsigned", "NO")]
    [TestCase("SilentPushDailyCounts", "AppId", "varchar(32)", "NO")]
    [TestCase("SilentPushDailyCounts", "DispatchCount", "int(11)", "NO")]
    [TestCase("SilentPushDailyCounts", "UpdatedAtUtc", "datetime(6)", "NO")]
    public void Migration_CreatesTheTypeTheModelMaps(string table, string column, string expectedType, string expectedNullable)
    {
        MigrateTo(_migrationUnderTest);

        var where = "WHERE table_schema = DATABASE() AND table_name = '" + table + "' AND column_name = '" + column + "'";
        Assert.That(Scalar("SELECT COLUMN_TYPE FROM information_schema.COLUMNS " + where), Is.EqualTo(expectedType));
        Assert.That(Scalar("SELECT IS_NULLABLE FROM information_schema.COLUMNS " + where), Is.EqualTo(expectedNullable));
    }

    [TestCase(typeof(NotificationDispatch), "NotificationDispatches")]
    [TestCase(typeof(NotificationDispatchDeviceFailure), "NotificationDispatchDeviceFailures")]
    [TestCase(typeof(SilentPushDailyCount), "SilentPushDailyCounts")]
    public void Migration_CreatesExactlyTheMappedColumns_AndUtf8mb4Text(Type entity, string table)
    {
        MigrateTo(_migrationUnderTest);

        var mapped = _dbContext.Model.FindEntityType(entity)
            .GetProperties().Select(p => p.GetColumnName()).OrderBy(c => c, StringComparer.Ordinal);
        Assert.That(Strings(
            "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + table + "' ORDER BY COLUMN_NAME"), Is.EqualTo(mapped));
        Assert.That(Strings(
            "SELECT DISTINCT CHARACTER_SET_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + table + "' AND CHARACTER_SET_NAME IS NOT NULL"), Is.EqualTo(new[] { "utf8mb4" }));
    }

    private static void AssertMigrated(string[] schema)
    {
        Assert.Multiple(() =>
        {
            Assert.That(schema, Does.Contain(NewIndex + "1|1|SendAtUtc"));
            Assert.That(schema, Does.Contain(NewIndex + "1|2|State"));
            Assert.That(schema, Does.Contain("NotificationDispatches|idx|IX_NotificationDispatches_DispatchedAtUtc|1|1|DispatchedAtUtc"));
            Assert.That(schema, Does.Contain("NotificationDispatches|idx|IX_NotificationDispatches_SdkSiteId_DispatchedAtUtc|1|1|SdkSiteId"));
            Assert.That(schema, Does.Contain("NotificationDispatches|idx|IX_NotificationDispatches_Kind_DispatchedAtUtc|1|1|Kind"));
            Assert.That(schema, Does.Contain("NotificationDispatches|idx|IX_NotificationDispatches_TaskNotificationId|1|1|TaskNotificationId"));
            Assert.That(schema, Does.Contain(
                "NotificationDispatchDeviceFailures|idx|IX_NotificationDispatchDeviceFailures_DeviceTokenId|1|1|DeviceTokenId"));
            Assert.That(schema, Does.Contain(
                "NotificationDispatchDeviceFailures|fk|FK_NotificationDispatchDeviceFailures_DispatchId|NotificationDispatches|CASCADE"));
            Assert.That(schema, Does.Contain(
                "SilentPushDailyCounts|idx|UX_SilentPushDailyCounts_Day_Site_Kind_App|0|4|AppId"));
        });
    }
}
