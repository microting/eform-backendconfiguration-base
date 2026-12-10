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
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Infrastructure.Data;
using Infrastructure.Data.Factories;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// NotificationSendLog when the database is unusable: it never throws into the sender and reports once.
// No database: the context factories below fail or block before any connection is made.
[TestFixture]
public class NotificationSendLogFailureUTest
{
    private static readonly TimeSpan ShortLimit = TimeSpan.FromMilliseconds(200);

    private sealed class ThrowingFactory : IDbContextFactory<BackendConfigurationPnDbContext>
    {
        public int Calls;

        public BackendConfigurationPnDbContext CreateDbContext()
        {
            Interlocked.Increment(ref Calls);
            throw new InvalidOperationException("database unavailable");
        }
    }

    // Blocks synchronously, as a driver stuck on a dead connection would.
    private sealed class BlockingFactory : IDbContextFactory<BackendConfigurationPnDbContext>
    {
        public readonly ManualResetEventSlim Release = new(false);

        public BackendConfigurationPnDbContext CreateDbContext()
        {
            Release.Wait(TimeSpan.FromSeconds(30));
            throw new InvalidOperationException("released");
        }
    }

    private readonly List<(Exception Error, string Message)> _reports = new();

    private void Report(Exception error, string message)
    {
        lock (_reports)
        {
            _reports.Add((error, message));
        }
    }

    [SetUp]
    public void Setup() => _reports.Clear();

    private static NotificationDispatchBuilder Dispatch(NotificationDispatchKind kind = NotificationDispatchKind.TailBiteOutbreak)
    {
        var builder = new NotificationDispatchBuilder(
            new NotificationDispatchSubject(kind, NotificationSender.PluginHost, "halebid", 42), 1);
        builder.FailedUnanswered(1, "timeout");
        return builder;
    }

    [Test]
    public async Task RecordAsync_FactoryThrows_ReportsOnce_AndDoesNotThrow()
    {
        var factory = new ThrowingFactory();
        var log = new NotificationSendLog(factory, Report);

        await log.RecordAsync(Dispatch());

        Assert.That(factory.Calls, Is.EqualTo(1));
        Assert.That(_reports, Has.Count.EqualTo(1));
        Assert.That(_reports[0].Error, Is.InstanceOf<InvalidOperationException>());
        Assert.That(_reports[0].Message, Does.Contain("TailBiteOutbreak").And.Contain("site 42").And.Contain("halebid"));
    }

    [Test]
    public async Task RecordAsync_SilentKind_FactoryThrows_ReportsOnce_AndDoesNotThrow()
    {
        var log = new NotificationSendLog(new ThrowingFactory(), Report);

        await log.RecordAsync(Dispatch(NotificationDispatchKind.CalendarChangeSilent));

        Assert.That(_reports, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task RecordAsync_BlockingFactory_ReturnsAfterTheTimeLimit_AndReports()
    {
        var factory = new BlockingFactory();
        var log = new NotificationSendLog(factory, Report, writeTimeout: ShortLimit);
        var watch = Stopwatch.StartNew();

        await log.RecordAsync(Dispatch());
        watch.Stop();
        factory.Release.Set();

        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(10)));
        Assert.That(_reports, Has.Count.EqualTo(1));
        Assert.That(_reports[0].Error, Is.InstanceOf<TimeoutException>());
        Assert.That(_reports[0].Message, Does.Contain("did not finish"));
    }

    [Test]
    public void ReportErrorThatThrows_IsSwallowed()
    {
        var log = new NotificationSendLog(new ThrowingFactory(), (_, _) => throw new InvalidOperationException("hook"));

        Assert.That(async () => await log.RecordAsync(Dispatch()), Throws.Nothing);
    }

    [Test]
    public async Task NullDispatch_IsReported_NotThrown()
    {
        var log = new NotificationSendLog(new ThrowingFactory(), Report);

        await log.RecordAsync(null);

        Assert.That(_reports, Has.Count.EqualTo(1));
        Assert.That(_reports[0].Error, Is.InstanceOf<ArgumentNullException>());
    }

    [Test]
    public async Task CallerCancellation_EndsQuietly()
    {
        var factory = new ThrowingFactory();
        var log = new NotificationSendLog(factory, Report);
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await log.RecordAsync(Dispatch(), cancelled.Token);

        Assert.That(factory.Calls, Is.EqualTo(0));
        Assert.That(_reports, Is.Empty);
    }

    // Port 1 on loopback: refused at once, no database is touched.
    private const string NoServer = "Server=127.0.0.1;Port=1;Database=none;User=none";

    [Test]
    public void ContextFactory_WithAGivenServerVersion_DoesNotDetect()
    {
        var factory = new NotificationLogContextFactory(NoServer, new MariaDbServerVersion(new Version(10, 8)));

        using var first = factory.CreateDbContext();
        using var second = factory.CreateDbContext();

        Assert.That(second, Is.Not.SameAs(first));
    }

    [Test]
    public void ContextFactory_FailedDetection_IsNotRetriedOnEveryCall()
    {
        var factory = new NotificationLogContextFactory(NoServer);

        Assert.That(() => factory.CreateDbContext(), Throws.Exception.Not.InstanceOf<InvalidOperationException>());
        var watch = Stopwatch.StartNew();
        Assert.That(() => factory.CreateDbContext(), Throws.InvalidOperationException);
        Assert.That(watch.Elapsed, Is.LessThan(TimeSpan.FromSeconds(1)));
    }

    [Test]
    public void Constructor_RequiresAFactoryAndAnErrorHook()
    {
        Assert.That(() => new NotificationSendLog(null, Report), Throws.ArgumentNullException);
        Assert.That(() => new NotificationSendLog(new ThrowingFactory(), null), Throws.ArgumentNullException);
    }

    [TestCase(NotificationDispatchKind.CalendarChangeSilent, true)]
    [TestCase(NotificationDispatchKind.TaskReminder, false)]
    [TestCase(NotificationDispatchKind.TaskReminderWithdraw, false)]
    [TestCase(NotificationDispatchKind.AdhocReminder, false)]
    [TestCase(NotificationDispatchKind.ChemicalAlert, false)]
    public void IsDailyCountOnly_OnlyForSilentCalendarPushes(NotificationDispatchKind kind, bool expected)
    {
        Assert.That(NotificationSendLog.IsDailyCountOnly(kind), Is.EqualTo(expected));
    }

    // The numbers are persisted: pin them.
    [TestCase(NotificationDispatchKind.TaskReminder, 1)]
    [TestCase(NotificationDispatchKind.TaskReminderWithdraw, 2)]
    [TestCase(NotificationDispatchKind.CalendarChangeSilent, 3)]
    [TestCase(NotificationDispatchKind.TailBiteOutbreak, 4)]
    [TestCase(NotificationDispatchKind.AdhocReminder, 5)]
    [TestCase(NotificationDispatchKind.TailBiteDailyReminder, 6)]
    [TestCase(NotificationDispatchKind.ChemicalAlert, 7)]
    [TestCase(NotificationDispatchKind.ChemicalAlertSummary, 8)]
    public void KindValues_AreStable(NotificationDispatchKind kind, int value)
    {
        Assert.That((int)kind, Is.EqualTo(value));
    }

    [TestCase(NotificationSender.PluginHost, 1)]
    [TestCase(NotificationSender.ServiceContainer, 2)]
    public void SenderValues_AreStable(NotificationSender sender, int value)
    {
        Assert.That((int)sender, Is.EqualTo(value));
    }
}
