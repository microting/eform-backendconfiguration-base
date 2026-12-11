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
using System.Threading.Tasks;
using Infrastructure.Data;
using Infrastructure.Data.Entities;
using Infrastructure.Data.Factories;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// NotificationSendLog against MariaDB, through NotificationLogContextFactory. Own database, migrated once.
[TestFixture]
public class NotificationSendLogUTest
{
    // Fresh per call so no token-shaped literal lives in the source.
    private static string Fcm() => Guid.NewGuid().ToString("N");

    private const string DatabaseName = "backend-configuration-pn-notification-send-log-tests";

    // Set in OneTimeSetUp: deriving it connects to the CI server.
    private static string DbAddress;

    // Sub-second, to check datetime(6) keeps it.
    private static readonly DateTime Now = new(2026, 12, 10, 8, 15, 30, 123, DateTimeKind.Utc);

    private BackendConfigurationPnDbContext _dbContext;
    private readonly List<(Exception Error, string Message)> _reports = new();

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
        _reports.Clear();
        _dbContext = CreateContext();
        _dbContext.Database.ExecuteSqlRaw(
            "SET FOREIGN_KEY_CHECKS = 0; TRUNCATE TABLE `NotificationDispatchDeviceFailures`; " +
            "TRUNCATE TABLE `NotificationDispatches`; TRUNCATE TABLE `SilentPushDailyCounts`; SET FOREIGN_KEY_CHECKS = 1;");
    }

    [TearDown]
    public void TearDown() => _dbContext.Dispose();

    private static BackendConfigurationPnDbContext CreateContext()
    {
        var dbContext = new BackendConfigurationPnContextFactory().CreateDbContext(new[] { DbAddress });
        dbContext.Database.SetCommandTimeout(600);
        return dbContext;
    }

    private NotificationSendLog Log(DateTime? now = null) => new(
        new NotificationLogContextFactory(DbAddress),
        (error, message) =>
        {
            lock (_reports)
            {
                _reports.Add((error, message));
            }
        },
        () => now ?? Now,
        TimeSpan.FromSeconds(30));

    private static DeviceToken Token(int id) => new()
    {
        Id = id,
        AppId = "eform",
        InstallationId = "install-" + id,
        FcmToken = Fcm(),
        SdkSiteId = 42,
        Platform = "ios",
        AppVersion = "3.2.0",
        DeviceModel = "iPhone15,2",
        OsVersion = "18.1"
    };

    private static NotificationDispatchBuilder Silent(int siteId = 42, string appId = "eform")
    {
        var builder = new NotificationDispatchBuilder(new NotificationDispatchSubject(
            NotificationDispatchKind.CalendarChangeSilent, NotificationSender.PluginHost, appId, siteId), 2);
        builder.Accepted(Token(1));
        builder.Failed(Token(2), "unregistered");
        builder.Pruned(Token(2));
        return builder;
    }

    [Test]
    public async Task RecordAsync_WritesOneDispatch_AndOnlyTheFailureRows_ReadBackAsUtc()
    {
        var builder = new NotificationDispatchBuilder(new NotificationDispatchSubject(
            NotificationDispatchKind.TaskReminder, NotificationSender.ServiceContainer, "eform", 42,
            TaskNotificationId: 9, PropertyId: 3, AreaRulePlanningId: 11, PlanDayKey: "2026-12-10",
            PlannedStartUtc: Now.AddMinutes(30)), 3);
        builder.Accepted(Token(1));
        builder.Failed(Token(2), "unregistered");
        builder.Pruned(Token(2));
        builder.Failed(Token(3), "internal");

        await Log().RecordAsync(builder);

        Assert.That(_reports, Is.Empty);
        var row = await _dbContext.NotificationDispatches.AsNoTracking().Include(d => d.DeviceFailures).SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(row.DispatchedAtUtc, Is.EqualTo(Now));
            Assert.That(row.DispatchedAtUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That(row.PlannedStartUtc, Is.EqualTo(Now.AddMinutes(30)));
            Assert.That(row.PlannedStartUtc!.Value.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That(row.Kind, Is.EqualTo(NotificationDispatchKind.TaskReminder));
            Assert.That(row.Sender, Is.EqualTo(NotificationSender.ServiceContainer));
            Assert.That(row.TaskNotificationId, Is.EqualTo(9));
            Assert.That((row.DeviceCount, row.SuccessCount, row.FailureCount, row.PrunedCount), Is.EqualTo((3, 1, 2, 1)));
            Assert.That(row.ErrorCode, Is.EqualTo("unregistered"));
            Assert.That(row.DeviceFailures.OrderBy(f => f.DeviceTokenId).Select(f => (f.DeviceTokenId, f.ErrorCode, f.Pruned)),
                Is.EqualTo(new[] { (2, "unregistered", true), (3, "internal", false) }));
            Assert.That(row.DeviceFailures.First().Platform, Is.EqualTo("ios"));
            Assert.That(row.DeviceFailures.First().DeviceModel, Is.EqualTo("iPhone15,2"));
        });
        Assert.That(await _dbContext.SilentPushDailyCounts.CountAsync(), Is.EqualTo(0));
    }

    [Test]
    public async Task RecordAsync_ZeroDevices_IsLogged()
    {
        await Log().RecordAsync(new NotificationDispatchBuilder(new NotificationDispatchSubject(
            NotificationDispatchKind.AdhocReminder, NotificationSender.ServiceContainer, "adhoc", 77), 0));

        var row = await _dbContext.NotificationDispatches.AsNoTracking().SingleAsync();
        Assert.That(row.DeviceCount, Is.EqualTo(0));
        Assert.That(row.SdkSiteId, Is.EqualTo(77));
    }

    [Test]
    public async Task RecordAsync_StoresTheTextAndSubject_AsOfTheCall()
    {
        var longBody = new string('b', 480) + " æøå " + new string('c', 100);
        var builder = new NotificationDispatchBuilder(new NotificationDispatchSubject(
                NotificationDispatchKind.TailBiteOutbreak, NotificationSender.PluginHost, "halebid", 42, PropertyId: 3), 1)
            .WithText("Udbrud af halebid", longBody)
            .WithSubject(NotificationDispatchSubjectType.TailBiteOutbreak, 17);
        builder.Accepted(Token(1));

        // Snapshotted before the first await: a sender that changes the builder afterwards changes nothing.
        var write = Log().RecordAsync(builder);
        builder.WithText("changed", "changed").WithSubject(NotificationDispatchSubjectType.AdhocTask, 99);
        await write;

        Assert.That(_reports, Is.Empty);
        var row = await _dbContext.NotificationDispatches.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(row.Title, Is.EqualTo("Udbrud af halebid"));
            Assert.That(row.Body, Is.EqualTo(longBody[..NotificationDispatchBuilder.MaxBodyLength]));
            Assert.That(row.SubjectType, Is.EqualTo(NotificationDispatchSubjectType.TailBiteOutbreak));
            Assert.That(row.SubjectId, Is.EqualTo(17));
        });
    }

    [Test]
    public async Task RecordAsync_WithoutText_StoresNulls()
    {
        await Log().RecordAsync(new NotificationDispatchBuilder(new NotificationDispatchSubject(
            NotificationDispatchKind.ChemicalAlertSummary, NotificationSender.ServiceContainer, "chemistry", 77), 0));

        var row = await _dbContext.NotificationDispatches.AsNoTracking().SingleAsync();
        Assert.That((row.Title, row.Body, row.SubjectType, row.SubjectId),
            Is.EqualTo(((string)null, (string)null, (NotificationDispatchSubjectType?)null, (int?)null)));
    }

    [Test]
    public async Task RecordAsync_SilentKind_GoesToTheDailyCountOnly()
    {
        await Log().RecordAsync(Silent());

        Assert.That(await _dbContext.NotificationDispatches.CountAsync(), Is.EqualTo(0));
        Assert.That(await _dbContext.NotificationDispatchDeviceFailures.CountAsync(), Is.EqualTo(0));
        Assert.That(await _dbContext.SilentPushDailyCounts.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task RecordAsync_SilentTwiceOnOneDay_SumsIntoOneRow()
    {
        await Log().RecordAsync(Silent());
        await Log(Now.AddHours(3)).RecordAsync(Silent());

        var row = await _dbContext.SilentPushDailyCounts.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(row.DayUtc, Is.EqualTo(new DateOnly(2026, 12, 10)));
            Assert.That(row.Kind, Is.EqualTo(NotificationDispatchKind.CalendarChangeSilent));
            Assert.That(row.AppId, Is.EqualTo("eform"));
            Assert.That(row.SdkSiteId, Is.EqualTo(42));
            Assert.That((row.DispatchCount, row.DeviceCount, row.SuccessCount, row.FailureCount, row.PrunedCount),
                Is.EqualTo((2, 4, 2, 2, 2)));
            Assert.That(row.UpdatedAtUtc, Is.EqualTo(Now.AddHours(3)));
            Assert.That(row.UpdatedAtUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
        });
    }

    [Test]
    public async Task RecordAsync_SilentNewUtcDay_SiteOrApp_IsANewRow()
    {
        await Log().RecordAsync(Silent());
        await Log(new DateTime(2026, 12, 11, 0, 0, 1, DateTimeKind.Utc)).RecordAsync(Silent());
        await Log().RecordAsync(Silent(siteId: 43));
        await Log().RecordAsync(Silent(appId: "halebid"));

        Assert.That(await _dbContext.SilentPushDailyCounts.CountAsync(), Is.EqualTo(4));
        Assert.That(await _dbContext.SilentPushDailyCounts.SumAsync(c => c.DispatchCount), Is.EqualTo(4));
    }

    [Test]
    public async Task RecordAsync_SilentConcurrentOnAFreshDay_OneRow_NoCountLost()
    {
        const int writers = 8;

        await Task.WhenAll(Enumerable.Range(0, writers).Select(_ => Task.Run(() => Log().RecordAsync(Silent()))));

        Assert.That(_reports, Is.Empty, string.Join("; ", _reports.Select(r => r.Error.Message)));
        var row = await _dbContext.SilentPushDailyCounts.AsNoTracking().SingleAsync();
        Assert.That(row.DispatchCount, Is.EqualTo(writers));
        Assert.That(row.DeviceCount, Is.EqualTo(2 * writers));
    }

    [Test]
    public async Task NotificationLogContextFactory_GivesWorkingContexts()
    {
        IDbContextFactory<BackendConfigurationPnDbContext> factory = new NotificationLogContextFactory(DbAddress);

        await using var first = factory.CreateDbContext();
        await using var second = await factory.CreateDbContextAsync();

        Assert.That(second, Is.Not.SameAs(first));
        Assert.That(await first.NotificationDispatches.CountAsync(), Is.EqualTo(0));
        Assert.That(await second.SilentPushDailyCounts.CountAsync(), Is.EqualTo(0));
    }
}
