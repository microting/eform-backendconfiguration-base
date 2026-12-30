// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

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

        await Assert.ThrowsAsync<DbUpdateException>(() => DbContext.SaveChangesAsync());
        DbContext.ChangeTracker.Clear();
        Assert.That(await DbContext.WorkerTaskBadgeCounts.CountAsync(), Is.EqualTo(1));
    }
}
