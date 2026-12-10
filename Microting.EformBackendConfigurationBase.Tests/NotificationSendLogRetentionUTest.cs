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
using Infrastructure.Const;
using Infrastructure.Data;
using Infrastructure.Data.Entities;
using Infrastructure.Data.Factories;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// NotificationSendLogRetention: one-year hard delete of the three send-log tables only. Own database.
[TestFixture]
public class NotificationSendLogRetentionUTest
{
    // Fresh per call so no token-shaped literal lives in the source.
    private static string Fcm() => Guid.NewGuid().ToString("N");

    private const string DatabaseName = "backend-configuration-pn-notification-send-log-retention-tests";

    // Set in OneTimeSetUp: deriving it connects to the CI server.
    private static string DbAddress;

    private static readonly DateTime Now = new(2026, 12, 10, 3, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Cutoff = NotificationSendLogRetention.CutoffFor(Now);

    private BackendConfigurationPnDbContext _dbContext;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        DbAddress = TestDatabase.AddressFor(DatabaseName);
        using var dbContext = CreateContext();
        dbContext.Database.EnsureDeleted();
        dbContext.Database.Migrate();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        using var dbContext = CreateContext();
        dbContext.Database.EnsureDeleted();
    }

    [SetUp]
    public void Setup()
    {
        _dbContext = CreateContext();
        _dbContext.Database.ExecuteSqlRaw(
            "SET FOREIGN_KEY_CHECKS = 0; TRUNCATE TABLE `NotificationDispatchDeviceFailures`; " +
            "TRUNCATE TABLE `NotificationDispatches`; TRUNCATE TABLE `SilentPushDailyCounts`; " +
            "TRUNCATE TABLE `TaskNotifications`; TRUNCATE TABLE `DeviceTokens`; SET FOREIGN_KEY_CHECKS = 1;");
    }

    [TearDown]
    public void TearDown() => _dbContext.Dispose();

    private static BackendConfigurationPnDbContext CreateContext()
    {
        var dbContext = new BackendConfigurationPnContextFactory().CreateDbContext(new[] { DbAddress });
        dbContext.Database.SetCommandTimeout(600);
        return dbContext;
    }

    private async Task<NotificationDispatch> AddDispatch(DateTime dispatchedAtUtc, int failures = 0)
    {
        var dispatch = new NotificationDispatch
        {
            DispatchedAtUtc = dispatchedAtUtc,
            Kind = NotificationDispatchKind.TaskReminder,
            Sender = NotificationSender.ServiceContainer,
            AppId = "eform",
            SdkSiteId = 42,
            DeviceCount = failures,
            FailureCount = failures
        };
        for (var i = 0; i < failures; i++)
        {
            dispatch.DeviceFailures.Add(new NotificationDispatchDeviceFailure { DeviceTokenId = i + 1, ErrorCode = "unregistered" });
        }

        _dbContext.NotificationDispatches.Add(dispatch);
        await _dbContext.SaveChangesAsync();
        return dispatch;
    }

    private async Task AddDailyCount(DateOnly day, int siteId = 42)
    {
        _dbContext.SilentPushDailyCounts.Add(new SilentPushDailyCount
        {
            DayUtc = day,
            SdkSiteId = siteId,
            Kind = NotificationDispatchKind.CalendarChangeSilent,
            AppId = "eform",
            DispatchCount = 1,
            UpdatedAtUtc = day.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
        });
        await _dbContext.SaveChangesAsync();
    }

    [Test]
    public void CutoffFor_IsOneYearBack()
    {
        Assert.That(NotificationSendLogRetention.RetentionAge, Is.EqualTo(TimeSpan.FromDays(365)));
        Assert.That(Cutoff, Is.EqualTo(Now.AddDays(-365)));
        Assert.That(Cutoff.Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    [Test]
    public async Task DeletesOnlyRowsOlderThanTheCutoff()
    {
        var old = await AddDispatch(Cutoff.AddSeconds(-1), failures: 2);
        var kept = await AddDispatch(Cutoff, failures: 1);
        var recent = await AddDispatch(Now.AddDays(-1), failures: 1);
        var cutoffDay = DateOnly.FromDateTime(Cutoff);
        await AddDailyCount(cutoffDay.AddDays(-1));
        await AddDailyCount(cutoffDay);

        var result = await NotificationSendLogRetention.DeleteOlderThanAsync(_dbContext, Cutoff);

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(result, Is.EqualTo(new NotificationSendLogPurgeResult(1, 2, 1, false)));
            Assert.That(await _dbContext.NotificationDispatches.Select(d => d.Id).ToListAsync(),
                Is.EquivalentTo(new[] { kept.Id, recent.Id }));
            Assert.That(await _dbContext.NotificationDispatchDeviceFailures.Select(f => f.NotificationDispatchId).ToListAsync(),
                Is.EquivalentTo(new[] { kept.Id, recent.Id }));
            Assert.That(await _dbContext.NotificationDispatchDeviceFailures.AnyAsync(f => f.NotificationDispatchId == old.Id), Is.False);
            Assert.That(await _dbContext.SilentPushDailyCounts.Select(c => c.DayUtc).ToListAsync(),
                Is.EqualTo(new[] { cutoffDay }));
        });
    }

    [Test]
    public async Task HonoursMaxRows_AndSaysWhenMoreRemain()
    {
        for (var i = 0; i < 5; i++)
        {
            await AddDispatch(Cutoff.AddDays(-10 + i), failures: 1);
            await AddDailyCount(DateOnly.FromDateTime(Cutoff).AddDays(-10 + i));
        }

        var first = await NotificationSendLogRetention.DeleteOlderThanAsync(_dbContext, Cutoff, maxRows: 3);
        var second = await NotificationSendLogRetention.DeleteOlderThanAsync(_dbContext, Cutoff, maxRows: 3);
        var third = await NotificationSendLogRetention.DeleteOlderThanAsync(_dbContext, Cutoff, maxRows: 3);

        await Assert.MultipleAsync(async () =>
        {
            Assert.That(first, Is.EqualTo(new NotificationSendLogPurgeResult(3, 3, 3, true)));
            Assert.That(second, Is.EqualTo(new NotificationSendLogPurgeResult(2, 2, 2, false)));
            Assert.That(third, Is.EqualTo(new NotificationSendLogPurgeResult(0, 0, 0, false)));
            Assert.That(await _dbContext.NotificationDispatches.CountAsync(), Is.EqualTo(0));
            Assert.That(await _dbContext.SilentPushDailyCounts.CountAsync(), Is.EqualTo(0));
        });
    }

    [Test]
    public async Task NeverTouchesTaskNotificationsOrDeviceTokens()
    {
        var longAgo = Cutoff.AddYears(-1);
        await AddDispatch(longAgo, failures: 1);
        _dbContext.TaskNotifications.Add(new TaskNotification
        {
            SdkSiteId = 42, PropertyId = 3, AreaRulePlanningId = 11, PlanDayKey = "2024-12-10",
            Kind = TaskNotificationKinds.TaskDue, PlannedStartUtc = longAgo, SendAtUtc = longAgo,
            Title = "t", Body = "b", State = TaskNotificationState.Sent, NextAttemptAtUtc = longAgo,
            CreatedAtUtc = longAgo, UpdatedAtUtc = longAgo
        });
        await _dbContext.SaveChangesAsync();
        var token = new DeviceToken { AppId = "eform", InstallationId = "install-1", FcmToken = Fcm(), SdkSiteId = 42 };
        await token.Create(_dbContext);
        _dbContext.Database.ExecuteSqlRaw("UPDATE `DeviceTokens` SET `CreatedAt` = '2023-01-01', `UpdatedAt` = '2023-01-01'");

        await NotificationSendLogRetention.DeleteOlderThanAsync(_dbContext, Cutoff);

        Assert.That(await _dbContext.NotificationDispatches.CountAsync(), Is.EqualTo(0));
        Assert.That(await _dbContext.TaskNotifications.CountAsync(), Is.EqualTo(1));
        Assert.That(await _dbContext.DeviceTokens.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public void RejectsALocalCutoff_AndANonPositiveBatch()
    {
        Assert.That(async () => await NotificationSendLogRetention.DeleteOlderThanAsync(_dbContext, DateTime.Now),
            Throws.ArgumentException);
        Assert.That(async () => await NotificationSendLogRetention.DeleteOlderThanAsync(_dbContext, Cutoff, maxRows: 0),
            Throws.InstanceOf<ArgumentOutOfRangeException>());
        Assert.That(() => NotificationSendLogRetention.CutoffFor(DateTime.Now), Throws.ArgumentException);
    }
}
