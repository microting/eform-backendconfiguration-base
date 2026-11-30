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
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literals, table names and migration ids.
#pragma warning disable EF1002, EF1003

// AddAppBadge: the WorkerTaskBadgeCounts table and DeviceToken.AppBadge, additive and guarded.
[TestFixture]
public class AppBadgeMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-app-badge-migration-tests";

    protected override string MigrationName => "AddAppBadge";

    private const string Table = "WorkerTaskBadgeCounts";

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_OnEmptyDatabase_CreatesTheTableAndColumns()
    {
        _dbContext.Database.EnsureDeleted();

        MigrateTo(_migrationUnderTest);

        AssertMigrated();
    }

    [Test]
    public void Migration_FromPreviousMigration_AddsOnlyTheTableAndTheAppBadgeColumns()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        AssertMigrated();
        var added = after.Except(before).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows that changed or disappeared");
            Assert.That(added.Where(row => !row.StartsWith(Table + "|", StringComparison.Ordinal)),
                Is.EquivalentTo(new[]
                {
                    after.Single(r => r.StartsWith("DeviceTokens|col|AppBadge|", StringComparison.Ordinal)),
                    after.Single(r => r.StartsWith("DeviceTokenVersions|col|AppBadge|", StringComparison.Ordinal))
                }),
                "outside the new table, only the AppBadge columns are added");
        });
    }

    [Test]
    public void Migration_RerunAfterPartialApplication_IsANoOp()
    {
        // A pod that died after the CREATE TABLE and the first ALTER, before EF recorded the migration.
        MigrateTo(_migrationUnderTest);
        _dbContext.Database.ExecuteSqlRaw("ALTER TABLE `DeviceTokenVersions` DROP COLUMN `AppBadge`");
        _dbContext.Database.ExecuteSqlRaw(
            "DELETE FROM `__EFMigrationsHistory` WHERE `MigrationId` = '" + _migrationUnderTest + "'");

        Assert.That(() => MigrateTo(_migrationUnderTest), Throws.Nothing);
        AssertMigrated();
    }

    [Test]
    public void Down_RemovesTheTableAndColumns_AndNothingElse()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);

        MigrateTo(_previousMigration);

        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));
    }

    // The SQL is hand-written (guarded), so pin that it creates what the model maps.
    [TestCase("WorkerTaskBadgeCounts", "Id", "int(11)", "NO")]
    [TestCase("WorkerTaskBadgeCounts", "SdkSiteId", "int(11)", "NO")]
    [TestCase("WorkerTaskBadgeCounts", "OpenTaskCount", "int(11)", "NO")]
    [TestCase("WorkerTaskBadgeCounts", "ComputedAtUtc", "datetime(6)", "NO")]
    [TestCase("WorkerTaskBadgeCounts", "CreatedAtUtc", "datetime(6)", "NO")]
    [TestCase("WorkerTaskBadgeCounts", "UpdatedAtUtc", "datetime(6)", "NO")]
    [TestCase("DeviceTokens", "AppBadge", "tinyint(1)", "NO")]
    [TestCase("DeviceTokenVersions", "AppBadge", "tinyint(1)", "NO")]
    public void Migration_CreatesTheTypeTheModelMaps(string table, string column, string expectedType, string expectedNullable)
    {
        MigrateTo(_migrationUnderTest);

        var where = "WHERE table_schema = DATABASE() AND table_name = '" + table + "' AND column_name = '" + column + "'";
        Assert.That(Scalar("SELECT COLUMN_TYPE FROM information_schema.COLUMNS " + where), Is.EqualTo(expectedType));
        Assert.That(Scalar("SELECT IS_NULLABLE FROM information_schema.COLUMNS " + where), Is.EqualTo(expectedNullable));
    }

    [Test]
    public void Migration_CreatesExactlyTheMappedColumns()
    {
        MigrateTo(_migrationUnderTest);

        var mapped = _dbContext.Model.FindEntityType(typeof(WorkerTaskBadgeCount))
            .GetProperties().Select(p => p.GetColumnName()).OrderBy(c => c, StringComparer.Ordinal);
        Assert.That(Strings(
            "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + Table + "' ORDER BY COLUMN_NAME"), Is.EqualTo(mapped));
    }

    // Existing installs get AppBadge false, and the column has a database default of false, so older
    // plugin and service builds that do not name the column can still insert rows.
    [Test]
    public void Migration_GivesExistingDeviceTokensAppBadgeFalse_AndOldInsertsStillWork()
    {
        InsertDeviceTokenWithoutAppBadge("install-1");

        MigrateTo(_migrationUnderTest);
        InsertDeviceTokenWithoutAppBadge("install-2");

        Assert.Multiple(() =>
        {
            Assert.That(Strings("SELECT CAST(`AppBadge` AS CHAR) FROM `DeviceTokens`"), Is.EqualTo(new[] { "0", "0" }));
            Assert.That(Strings("SELECT CAST(`AppBadge` AS CHAR) FROM `DeviceTokenVersions`"), Is.EqualTo(new[] { "0", "0" }));
            foreach (var table in new[] { "DeviceTokens", "DeviceTokenVersions" })
            {
                Assert.That(Scalar(
                    "SELECT COLUMN_DEFAULT FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
                    "AND table_name = '" + table + "' AND column_name = 'AppBadge'"), Is.EqualTo("0"), table);
            }
        });
        Assert.That(_dbContext.DeviceTokens.AsNoTracking().Select(x => x.AppBadge).ToList(), Is.EqualTo(new[] { false, false }));
    }

    // The INSERT an older build issues: every column the model had before this migration, no AppBadge.
    private void InsertDeviceTokenWithoutAppBadge(string installationId)
    {
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `DeviceTokens` (`AppId`, `InstallationId`, `FcmToken`, `SdkSiteId`, `Platform`, `TaskReminders`, " +
            "`CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
            "VALUES ('eform', '" + installationId + "', 'token', 7, 'ios', 1, NOW(6), NOW(6), 'created', 0, 0, 1)");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `DeviceTokenVersions` (`DeviceTokenId`, `AppId`, `InstallationId`, `FcmToken`, `SdkSiteId`, " +
            "`Platform`, `TaskReminders`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, " +
            "`UpdatedByUserId`, `Version`) " +
            "VALUES (1, 'eform', '" + installationId + "', 'token', 7, 'ios', 1, NOW(6), NOW(6), 'created', 0, 0, 1)");
    }

    private void AssertMigrated()
    {
        Assert.Multiple(() =>
        {
            Assert.That(IndexColumns("PRIMARY"), Is.EqualTo(new[] { "Id" }));
            Assert.That(IndexColumns("UX_WorkerTaskBadgeCounts_SdkSiteId"), Is.EqualTo(new[] { "SdkSiteId" }));
            Assert.That(Convert.ToInt32(Scalar(
                "SELECT MAX(NON_UNIQUE) FROM information_schema.STATISTICS WHERE table_schema = DATABASE() " +
                "AND table_name = '" + Table + "' AND index_name = 'UX_WorkerTaskBadgeCounts_SdkSiteId'")),
                Is.EqualTo(0), "unique");
            Assert.That(Strings(
                    "SELECT DISTINCT INDEX_NAME FROM information_schema.STATISTICS WHERE table_schema = DATABASE() " +
                    "AND table_name = '" + Table + "' ORDER BY INDEX_NAME"),
                Is.EqualTo(new[] { "PRIMARY", "UX_WorkerTaskBadgeCounts_SdkSiteId" }), "exactly these indexes");
            Assert.That(ColumnCount("DeviceTokens", "AppBadge"), Is.EqualTo(1));
            Assert.That(ColumnCount("DeviceTokenVersions", "AppBadge"), Is.EqualTo(1));
        });
    }

    private List<string> IndexColumns(string index) => Strings(
        "SELECT COLUMN_NAME FROM information_schema.STATISTICS WHERE table_schema = DATABASE() " +
        "AND table_name = '" + Table + "' AND index_name = '" + index + "' ORDER BY SEQ_IN_INDEX");

    private int ColumnCount(string table, string column) => Convert.ToInt32(Scalar(
        "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
        "AND table_name = '" + table + "' AND column_name = '" + column + "'"));
}
