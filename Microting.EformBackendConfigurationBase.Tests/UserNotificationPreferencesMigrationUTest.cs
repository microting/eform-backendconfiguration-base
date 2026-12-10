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

// AddUserNotificationPreferences: two new tables, additive and guarded.
[TestFixture]
public class UserNotificationPreferencesMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-notification-prefs-migration-tests";

    protected override string MigrationName => "AddUserNotificationPreferences";

    private static readonly string[] NewTables = { "UserNotificationPreferences", "UserNotificationPreferenceVersions" };

    private static bool InNewTable(string row) => NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_FromPreviousMigration_AddsOnlyTheTwoTables()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows that changed or disappeared");
            Assert.That(after.Except(before).Where(row => !InNewTable(row)), Is.Empty, "rows outside the new tables");
            Assert.That(after.Where(InNewTable), Does.Contain(
                "UserNotificationPreferences|idx|IX_UserNotificationPreferences_SdkSiteId_AppId|0|1|SdkSiteId"));
            Assert.That(after.Where(InNewTable), Does.Contain(
                "UserNotificationPreferences|idx|IX_UserNotificationPreferences_SdkSiteId_AppId|0|2|AppId"));
            Assert.That(after.Where(InNewTable), Does.Contain(
                "UserNotificationPreferences|idx|IX_UserNotificationPreferences_EformUserId|0|1|EformUserId"));
        });
    }

    [Test]
    public void Migration_RerunAfterPartialApplication_IsANoOp()
    {
        // A pod that died after the first CREATE TABLE, before EF recorded the migration.
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();
        _dbContext.Database.ExecuteSqlRaw("DROP TABLE `UserNotificationPreferenceVersions`");
        _dbContext.Database.ExecuteSqlRaw(
            "DELETE FROM `__EFMigrationsHistory` WHERE `MigrationId` = '" + _migrationUnderTest + "'");

        Assert.That(() => MigrateTo(_migrationUnderTest), Throws.Nothing);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    [Test]
    public void DownThenUp_GivesTheSameSchema()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();

        MigrateTo(_previousMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before), "Down removes exactly the two tables");

        MigrateTo(_migrationUnderTest);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    [TestCase(typeof(UserNotificationPreference), "UserNotificationPreferences")]
    [TestCase(typeof(UserNotificationPreferenceVersion), "UserNotificationPreferenceVersions")]
    public void Migration_CreatesExactlyTheMappedColumns(Type entity, string table)
    {
        MigrateTo(_migrationUnderTest);

        var mapped = _dbContext.Model.FindEntityType(entity)
            .GetProperties().Select(p => p.GetColumnName()).OrderBy(c => c, StringComparer.Ordinal);
        Assert.That(Strings(
            "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + table + "' ORDER BY COLUMN_NAME"), Is.EqualTo(mapped));
    }
}
