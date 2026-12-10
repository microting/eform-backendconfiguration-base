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

namespace Microting.EformBackendConfigurationBase.Infrastructure.Helpers;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Data;
using Data.Entities;
using Enum;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Writes the push notification send log. Every FCM sender (plugin and service) builds a
/// <see cref="NotificationDispatchBuilder"/> in its token loop and records it once, after the loop.
/// <para>
/// Log a send whenever the sender decided to send, including a site with no usable device
/// (DeviceCount 0). Do not log a send skipped because push is switched off.
/// </para>
/// <para>
/// Never throws and never blocks the sender for long: every failure (database down, missing table,
/// time limit) is passed to the host's error callback and swallowed. The caller's cancellation ends
/// the call quietly.
/// </para>
/// </summary>
public interface INotificationSendLog
{
    /// <summary>
    /// Inserts the dispatch and its device rows (one SaveChanges, on a context of its own).
    /// <para>
    /// A silent kind (<see cref="NotificationDispatchKind.CalendarChangeSilent"/>) is instead added to
    /// its UTC day's <see cref="SilentPushDailyCount"/> row (site, kind, app): an in-place increment,
    /// or an insert when the row is missing; if a concurrent writer inserts it first, that row is
    /// incremented. No dispatch or device rows.
    /// </para>
    /// </summary>
    Task RecordAsync(NotificationDispatchBuilder dispatch, CancellationToken cancellationToken = default);
}

/// <inheritdoc />
public sealed class NotificationSendLog : INotificationSendLog
{
    /// <summary>The longest a record call waits for the database before giving up and reporting.</summary>
    public static readonly TimeSpan WriteTimeout = TimeSpan.FromSeconds(5);

    private readonly IDbContextFactory<BackendConfigurationPnDbContext> _contextFactory;
    private readonly Action<Exception, string> _reportError;
    private readonly Func<DateTime> _utcNow;
    private readonly TimeSpan _writeTimeout;

    /// <param name="contextFactory">Contexts of the log's own (normally a
    /// <see cref="Data.Factories.NotificationLogContextFactory"/>); each record call creates and disposes
    /// one.</param>
    /// <param name="reportError">The host's error hook (Sentry, console, ILogger); called once per failed
    /// record with the exception and a message holding ids only. An exception it throws is swallowed.</param>
    /// <param name="utcNow">Clock, for tests; default <see cref="DateTime.UtcNow"/>.</param>
    /// <param name="writeTimeout">Time limit per record call, for tests; default
    /// <see cref="WriteTimeout"/>.</param>
    public NotificationSendLog(
        IDbContextFactory<BackendConfigurationPnDbContext> contextFactory,
        Action<Exception, string> reportError,
        Func<DateTime> utcNow = null,
        TimeSpan? writeTimeout = null)
    {
        _contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        _reportError = reportError ?? throw new ArgumentNullException(nameof(reportError));
        _utcNow = utcNow ?? (() => DateTime.UtcNow);
        _writeTimeout = writeTimeout ?? WriteTimeout;
    }

    /// <summary>Kinds that are counted per day (<see cref="SilentPushDailyCount"/>), never a dispatch row.</summary>
    internal static bool IsDailyCountOnly(NotificationDispatchKind kind) =>
        kind == NotificationDispatchKind.CalendarChangeSilent;

    /// <inheritdoc />
    public Task RecordAsync(NotificationDispatchBuilder dispatch, CancellationToken cancellationToken = default) =>
        RecordCoreAsync(dispatch, dispatch != null && IsDailyCountOnly(dispatch.Subject.Kind), cancellationToken);

    private async Task RecordCoreAsync(NotificationDispatchBuilder dispatch, bool silent, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return;
        }

        CancellationTokenSource timeLimit = null;
        Task write = null;
        try
        {
            ArgumentNullException.ThrowIfNull(dispatch);
            var nowUtc = NotificationDispatchBuilder.AsUtc(_utcNow());

            // Taken from the builder before any await, so a sender that moves on after a time-out
            // cannot change what is written.
            Func<CancellationToken, Task> work;
            if (silent)
            {
                var increment = SilentIncrement.From(dispatch, nowUtc);
                work = token => WriteSilentAsync(increment, token);
            }
            else
            {
                var row = dispatch.Build(nowUtc);
                work = token => WriteDispatchAsync(row, token);
            }

            timeLimit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeLimit.CancelAfter(_writeTimeout);
            var token = timeLimit.Token;

            // Task.Run: a context factory or driver that blocks synchronously must not hold the
            // sender beyond the time limit either.
            // CancellationToken.None: a starved pool that starts the work late must still end in the
            // time-out below, not in a cancelled Task.Run.
            write = Task.Run(() => work(token), CancellationToken.None);
            await write.WaitAsync(_writeTimeout, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // The caller is stopping; nothing to report.
        }
        catch (Exception ex)
        {
            Report(ex, dispatch, ex is TimeoutException or OperationCanceledException
                ? $"did not finish within {_writeTimeout.TotalSeconds:0.#} s"
                : "failed");
        }
        finally
        {
            if (write is { IsCompleted: false })
            {
                // Timed out: stop it, observe its outcome, then release the time limit.
                var pending = timeLimit;
                pending.Cancel();
                _ = write.ContinueWith(t =>
                {
                    _ = t.Exception;
                    pending.Dispose();
                }, CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
            }
            else
            {
                timeLimit?.Dispose();
            }
        }
    }

    private async Task WriteDispatchAsync(NotificationDispatch row, CancellationToken cancellationToken)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        db.NotificationDispatches.Add(row);
        await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task WriteSilentAsync(SilentIncrement increment, CancellationToken cancellationToken)
    {
        await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        if (await IncrementAsync(db, increment, cancellationToken).ConfigureAwait(false) > 0)
        {
            return;
        }

        db.SilentPushDailyCounts.Add(increment.NewRow());
        try
        {
            await db.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return;
        }
        catch (DbUpdateException insertFailed)
        {
            // Most likely a concurrent writer inserted the day's row first (unique key): add to it.
            db.ChangeTracker.Clear();
            if (await IncrementAsync(db, increment, cancellationToken).ConfigureAwait(false) > 0)
            {
                return;
            }

            throw new InvalidOperationException(
                "The silent push daily count could neither be inserted nor incremented.", insertFailed);
        }
    }

    private static Task<int> IncrementAsync(
        BackendConfigurationPnDbContext db, SilentIncrement increment, CancellationToken cancellationToken) =>
        db.SilentPushDailyCounts
            .Where(c => c.DayUtc == increment.DayUtc && c.SdkSiteId == increment.SdkSiteId
                        && c.Kind == increment.Kind && c.AppId == increment.AppId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.DispatchCount, c => c.DispatchCount + 1)
                .SetProperty(c => c.DeviceCount, c => c.DeviceCount + increment.DeviceCount)
                .SetProperty(c => c.SuccessCount, c => c.SuccessCount + increment.SuccessCount)
                .SetProperty(c => c.FailureCount, c => c.FailureCount + increment.FailureCount)
                .SetProperty(c => c.PrunedCount, c => c.PrunedCount + increment.PrunedCount)
                .SetProperty(c => c.UpdatedAtUtc, increment.NowUtc), cancellationToken);

    private void Report(Exception exception, NotificationDispatchBuilder dispatch, string what)
    {
        var subject = dispatch?.Subject;
        var message = subject == null
            ? $"Notification send log: record {what} (no dispatch given)."
            : $"Notification send log: recording {subject.Kind} from {subject.Sender} to site {subject.SdkSiteId} " +
              $"(app {NotificationDispatchBuilder.AppIdOf(subject)}) {what}.";
        try
        {
            _reportError(exception, message);
        }
        catch
        {
            // The error hook must not break the sender either.
        }
    }

    private sealed record SilentIncrement(
        DateOnly DayUtc, int SdkSiteId, NotificationDispatchKind Kind, string AppId,
        int DeviceCount, int SuccessCount, int FailureCount, int PrunedCount, DateTime NowUtc)
    {
        public static SilentIncrement From(NotificationDispatchBuilder dispatch, DateTime nowUtc) => new(
            DateOnly.FromDateTime(nowUtc), dispatch.Subject.SdkSiteId, dispatch.Subject.Kind,
            NotificationDispatchBuilder.AppIdOf(dispatch.Subject), dispatch.DeviceCount, dispatch.SuccessCount,
            dispatch.FailureCount, dispatch.PrunedCount, nowUtc);

        public SilentPushDailyCount NewRow() => new()
        {
            DayUtc = DayUtc,
            SdkSiteId = SdkSiteId,
            Kind = Kind,
            AppId = AppId,
            DispatchCount = 1,
            DeviceCount = DeviceCount,
            SuccessCount = SuccessCount,
            FailureCount = FailureCount,
            PrunedCount = PrunedCount,
            UpdatedAtUtc = NowUtc
        };
    }
}
