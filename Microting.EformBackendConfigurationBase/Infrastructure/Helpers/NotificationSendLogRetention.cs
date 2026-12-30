// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Helpers;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Data;
using Microsoft.EntityFrameworkCore;

/// <summary>What one <see cref="NotificationSendLogRetention.DeleteOlderThanAsync"/> batch deleted.</summary>
/// <param name="Dispatches">NotificationDispatches rows.</param>
/// <param name="DeviceFailures">NotificationDispatchDeviceFailures rows of those dispatches.</param>
/// <param name="DailyCounts">SilentPushDailyCounts rows.</param>
/// <param name="HasMore">A full batch was deleted from a table, so older rows may remain: call again.</param>
public sealed record NotificationSendLogPurgeResult(int Dispatches, int DeviceFailures, int DailyCounts, bool HasMore);

/// <summary>
/// Clean-up of the push notification send log: rows older than <see cref="RetentionAge"/> are
/// physically deleted (approved hard delete, for the three send-log tables only; nothing else is
/// touched). Run it in batches from one place (the service container), repeating while
/// <see cref="NotificationSendLogPurgeResult.HasMore"/>.
/// </summary>
public static class NotificationSendLogRetention
{
    /// <summary>How long the send log is kept.</summary>
    public static readonly TimeSpan RetentionAge = TimeSpan.FromDays(365);

    /// <summary>The cut-off for <paramref name="nowUtc"/>: rows before it are deleted.</summary>
    public static DateTime CutoffFor(DateTime nowUtc)
    {
        RequireUtc(nowUtc, nameof(nowUtc));
        return DateTime.SpecifyKind(nowUtc, DateTimeKind.Utc) - RetentionAge;
    }

    /// <summary>
    /// Deletes one batch: up to <paramref name="maxRows"/> of the oldest dispatches before
    /// <paramref name="cutoffUtc"/> together with their device rows (explicitly, by the batch's ids,
    /// before the dispatches), then up to <paramref name="maxRows"/> daily-count rows whose UTC day is
    /// before the cut-off's day. Set-based deletes only.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="cutoffUtc"/> is a Local time.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxRows"/> is not positive.</exception>
    public static async Task<NotificationSendLogPurgeResult> DeleteOlderThanAsync(
        BackendConfigurationPnDbContext dbContext,
        DateTime cutoffUtc,
        int maxRows = 1000,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxRows);
        RequireUtc(cutoffUtc, nameof(cutoffUtc));
        var cutoff = DateTime.SpecifyKind(cutoffUtc, DateTimeKind.Utc);

        var ids = await dbContext.NotificationDispatches
            .Where(d => d.DispatchedAtUtc < cutoff)
            .OrderBy(d => d.Id)
            .Select(d => d.Id)
            .Take(maxRows)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        var deviceFailures = 0;
        var dispatches = 0;
        if (ids.Count > 0)
        {
            deviceFailures = await dbContext.NotificationDispatchDeviceFailures
                .Where(f => ids.Contains(f.NotificationDispatchId))
                .ExecuteDeleteAsync(cancellationToken)
                .ConfigureAwait(false);
            dispatches = await dbContext.NotificationDispatches
                .Where(d => ids.Contains(d.Id))
                .ExecuteDeleteAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        var cutoffDay = DateOnly.FromDateTime(cutoff);
        var dailyCounts = await dbContext.SilentPushDailyCounts
            .Where(c => c.DayUtc < cutoffDay)
            .OrderBy(c => c.Id)
            .Take(maxRows)
            .ExecuteDeleteAsync(cancellationToken)
            .ConfigureAwait(false);

        return new NotificationSendLogPurgeResult(
            dispatches, deviceFailures, dailyCounts, ids.Count == maxRows || dailyCounts == maxRows);
    }

    private static void RequireUtc(DateTime value, string name)
    {
        if (value.Kind == DateTimeKind.Local)
        {
            throw new ArgumentException("Times must be UTC.", name);
        }
    }
}
