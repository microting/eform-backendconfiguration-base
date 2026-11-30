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
using System.Threading.Tasks;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// DeviceToken.AppBadge and the per-worker WorkerTaskBadgeCount row, on the fully migrated model.
[TestFixture]
public class AppBadgeUTest : DbTestFixture
{
    private static DeviceToken NewDeviceToken(string installationId) => new()
    {
        AppId = "eform",
        InstallationId = installationId,
        FcmToken = "fcm-" + installationId,
        SdkSiteId = 42,
        Platform = "ios",
        CreatedByUserId = 1,
        UpdatedByUserId = 1,
    };

    [Test]
    public async Task DeviceToken_CreatedWithoutAppBadge_IsFalse()
    {
        await NewDeviceToken("install-default").Create(DbContext);

        Assert.That(DbContext.DeviceTokens.AsNoTracking().Single().AppBadge, Is.False);
        Assert.That(DbContext.DeviceTokenVersions.AsNoTracking().Single().AppBadge, Is.False);
    }

    // DeviceTokenVersion is filled by property name; a missing property would drop the value silently.
    [Test]
    public async Task DeviceToken_AppBadge_IsCopiedToTheVersionRow()
    {
        var install = NewDeviceToken("install-badge");
        install.AppBadge = true;
        await install.Create(DbContext);

        install.AppBadge = false;
        await install.Update(DbContext);

        var versions = DbContext.DeviceTokenVersions.AsNoTracking().OrderBy(v => v.Version).ToList();
        Assert.That(versions.Select(v => v.AppBadge), Is.EqualTo(new[] { true, false }));
        Assert.That(DbContext.DeviceTokens.AsNoTracking().Single().AppBadge, Is.False);
    }

    // An older plugin or service build does not know the column; its INSERT must still succeed.
    [Test]
    public void DeviceToken_InsertWithoutTheAppBadgeColumn_SucceedsAsFalse()
    {
        DbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `DeviceTokens` (`AppId`, `InstallationId`, `FcmToken`, `SdkSiteId`, `Platform`, `TaskReminders`, " +
            "`CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
            "VALUES ('eform', 'install-old-build', 'token', 7, 'ios', 1, NOW(6), NOW(6), 'created', 0, 0, 1)");
        DbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `DeviceTokenVersions` (`DeviceTokenId`, `AppId`, `InstallationId`, `FcmToken`, `SdkSiteId`, " +
            "`Platform`, `TaskReminders`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, " +
            "`UpdatedByUserId`, `Version`) " +
            "VALUES (1, 'eform', 'install-old-build', 'token', 7, 'ios', 1, NOW(6), NOW(6), 'created', 0, 0, 1)");

        Assert.That(DbContext.DeviceTokens.AsNoTracking().Single().AppBadge, Is.False);
        Assert.That(DbContext.DeviceTokenVersions.AsNoTracking().Single().AppBadge, Is.False);
    }

    [Test]
    public async Task WorkerTaskBadgeCount_RoundTrips_WithUtcTimes()
    {
        var now = new DateTime(2026, 11, 30, 23, 30, 0, DateTimeKind.Utc);
        DbContext.WorkerTaskBadgeCounts.Add(new WorkerTaskBadgeCount
        {
            SdkSiteId = 42,
            OpenTaskCount = 3,
            ComputedAtUtc = now,
            CreatedAtUtc = now,
            UpdatedAtUtc = now,
        });
        await DbContext.SaveChangesAsync();

        var row = await DbContext.WorkerTaskBadgeCounts.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(row.SdkSiteId, Is.EqualTo(42));
            Assert.That(row.OpenTaskCount, Is.EqualTo(3));
            Assert.That(row.ComputedAtUtc, Is.EqualTo(now));
            Assert.That(row.ComputedAtUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That(row.CreatedAtUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That(row.UpdatedAtUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
        });
    }

    [Test]
    public async Task WorkerTaskBadgeCount_SecondRowForTheSameWorker_Throws()
    {
        var now = DateTime.UtcNow;
        DbContext.WorkerTaskBadgeCounts.Add(new WorkerTaskBadgeCount
        {
            SdkSiteId = 42, OpenTaskCount = 1, ComputedAtUtc = now, CreatedAtUtc = now, UpdatedAtUtc = now,
        });
        await DbContext.SaveChangesAsync();
        DbContext.ChangeTracker.Clear();

        DbContext.WorkerTaskBadgeCounts.Add(new WorkerTaskBadgeCount
        {
            SdkSiteId = 42, OpenTaskCount = 2, ComputedAtUtc = now, CreatedAtUtc = now, UpdatedAtUtc = now,
        });

        Assert.ThrowsAsync<DbUpdateException>(() => DbContext.SaveChangesAsync());
        DbContext.ChangeTracker.Clear();
        Assert.That(await DbContext.WorkerTaskBadgeCounts.CountAsync(), Is.EqualTo(1));
    }
}
