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

using System.Linq;
using System.Threading.Tasks;
using eForm.Infrastructure.Constants;
using Infrastructure.Data.Entities;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public class UserNotificationPreferenceUTest : DbTestFixture
{
    private static UserNotificationPreference Site(int siteId, string appId)
    {
        var row = UserNotificationPreferenceDefaults.ForSite(siteId, appId);
        row.CreatedByUserId = 1;
        row.UpdatedByUserId = 1;
        return row;
    }

    private static UserNotificationPreference User(int userId)
    {
        var row = UserNotificationPreferenceDefaults.ForUser(userId);
        row.CreatedByUserId = 1;
        row.UpdatedByUserId = 1;
        return row;
    }

    [Test]
    public async Task Create_WritesRowAndVersion()
    {
        var row = Site(11, "adhoc");
        row.QuietHoursEnabled = false;
        row.CommentEnabled = false;
        row.QuietStartMinutes = 1320;
        row.EmailMode = AdhocEmailMode.PerEvent;

        await row.Create(DbContext);

        var saved = await DbContext.UserNotificationPreferences.AsNoTracking().SingleAsync();
        Assert.That(saved.SdkSiteId, Is.EqualTo(11));
        Assert.That(saved.AppId, Is.EqualTo("adhoc"));
        Assert.That(saved.EformUserId, Is.Null);
        // A false is written as false, not replaced by the column default (true).
        Assert.That(saved.QuietHoursEnabled, Is.False);
        Assert.That(saved.CommentEnabled, Is.False);
        Assert.That(saved.NewTaskEnabled, Is.True);
        Assert.That(saved.QuietStartMinutes, Is.EqualTo(1320));
        Assert.That(saved.EmailMode, Is.EqualTo(AdhocEmailMode.PerEvent));
        Assert.That(saved.WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));

        var version = await DbContext.UserNotificationPreferenceVersions.AsNoTracking().SingleAsync();
        Assert.That(version.UserNotificationPreferenceId, Is.EqualTo(row.Id));
        Assert.That(version.SdkSiteId, Is.EqualTo(11));
        Assert.That(version.AppId, Is.EqualTo("adhoc"));
        Assert.That(version.QuietHoursEnabled, Is.False);
        Assert.That(version.CommentEnabled, Is.False);
        Assert.That(version.EmailMode, Is.EqualTo(AdhocEmailMode.PerEvent));
    }

    [Test]
    public async Task RawInsert_GetsTheDefaults()
    {
        await DbContext.Database.ExecuteSqlRawAsync(
            "INSERT INTO UserNotificationPreferences (SdkSiteId, AppId, CreatedAt, CreatedByUserId, UpdatedByUserId, Version) "
            + "VALUES (12, 'adhoc', UTC_TIMESTAMP(), 1, 1, 1)");

        var row = await DbContext.UserNotificationPreferences.AsNoTracking().SingleAsync();
        Assert.That(row.QuietHoursEnabled, Is.EqualTo(UserNotificationPreferenceDefaults.QuietHoursEnabled));
        Assert.That(row.QuietStartMinutes, Is.EqualTo(UserNotificationPreferenceDefaults.QuietStartMinutes));
        Assert.That(row.QuietEndMinutes, Is.EqualTo(UserNotificationPreferenceDefaults.QuietEndMinutes));
        Assert.That(row.NewTaskEnabled, Is.EqualTo(UserNotificationPreferenceDefaults.NewTaskEnabled));
        Assert.That(row.CommentEnabled, Is.EqualTo(UserNotificationPreferenceDefaults.CommentEnabled));
        Assert.That(row.CompletedEnabled, Is.EqualTo(UserNotificationPreferenceDefaults.CompletedEnabled));
        Assert.That(row.OverdueEnabled, Is.EqualTo(UserNotificationPreferenceDefaults.OverdueEnabled));
        Assert.That(row.GpsOnCompletion, Is.EqualTo(UserNotificationPreferenceDefaults.GpsOnCompletion));
        Assert.That(row.EmailMode, Is.EqualTo(UserNotificationPreferenceDefaults.EmailMode));
    }

    [Test]
    public async Task SiteAndApp_IsUnique()
    {
        await Site(13, "adhoc").Create(DbContext);
        await Site(13, "eform").Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await Site(13, "adhoc").Create(DbContext));
    }

    [Test]
    public async Task SiteAndApp_IsUnique_EvenWhenRemoved()
    {
        var first = Site(14, "adhoc");
        await first.Create(DbContext);
        await first.Delete(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await Site(14, "adhoc").Create(DbContext));
    }

    [Test]
    public async Task EformUserId_IsUnique()
    {
        await User(21).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await User(21).Create(DbContext));
    }

    [Test]
    public async Task ManyRowsWithNullUserId_AreAllowed()
    {
        await Site(15, "adhoc").Create(DbContext);
        await Site(16, "adhoc").Create(DbContext);
        await User(22).Create(DbContext);
        await User(23).Create(DbContext);

        Assert.That(await DbContext.UserNotificationPreferences.CountAsync(), Is.EqualTo(4));
    }
}
