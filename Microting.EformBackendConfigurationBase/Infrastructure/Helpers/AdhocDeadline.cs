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
using Enum;

/// <summary>
/// Adhoc deadlines (spec §8). A deadline is tenant-local wall-clock: DeadlineDate plus
/// DeadlineTimeMinutes, or the end of that day when no time is set. Every "now" passed in is UTC,
/// and every instant returned is UTC (DateTimeKind.Utc). One implementation for the index sort, the
/// reminder job and the list chips.
/// </summary>
public static class AdhocDeadline
{
    private const int MinutesPerDay = 24 * 60;

    private static readonly TimeSpan EndOfDay = new(23, 59, 59);

    /// <summary>
    /// The deadline instant in UTC: local <paramref name="date"/> + <paramref name="timeMinutes"/>,
    /// or 23:59:59 local when <paramref name="timeMinutes"/> is null. A local time that does not
    /// exist (spring gap) is moved forward by the zone's DST delta; a local time that exists twice
    /// (autumn) is read as standard time.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="timeMinutes"/> is outside 0..1439.</exception>
    public static DateTime EffectiveUtc(DateOnly date, int? timeMinutes, TimeZoneInfo zone)
    {
        if (timeMinutes is < 0 or >= MinutesPerDay)
        {
            throw new ArgumentOutOfRangeException(nameof(timeMinutes), timeMinutes, "Must be 0..1439 minutes from midnight.");
        }

        var timeOfDay = timeMinutes.HasValue ? TimeSpan.FromMinutes(timeMinutes.Value) : EndOfDay;
        return LocalToUtc(date.ToDateTime(TimeOnly.MinValue) + timeOfDay, zone);
    }

    /// <summary>
    /// Local midnight of <paramref name="date"/> in UTC: what AdhocTasks.Deadline and the gRPC
    /// deadline Timestamp carry for old clients (spec §4.2, §11.6).
    /// </summary>
    public static DateTime LegacyDeadlineUtc(DateOnly date, TimeZoneInfo zone) =>
        LocalToUtc(date.ToDateTime(TimeOnly.MinValue), zone);

    /// <summary>
    /// The deadline date of a legacy AdhocTasks.Deadline (spec §7.3): a value at exactly 00:00:00 is
    /// web wall-clock stored with a literal Z, so its date part is the date; any other value is a UTC
    /// instant, and its date in <paramref name="zone"/> is the date.
    /// </summary>
    public static DateOnly FromLegacy(DateTime deadline, TimeZoneInfo zone)
    {
        if (deadline.TimeOfDay == TimeSpan.Zero)
        {
            return DateOnly.FromDateTime(deadline);
        }

        return LocalDate(deadline, zone);
    }

    /// <summary>The tenant's date at <paramref name="utcNow"/>.</summary>
    public static DateOnly Today(DateTime utcNow, TimeZoneInfo zone) => LocalDate(utcNow, zone);

    /// <summary>True when there is a deadline and <paramref name="utcNow"/> is past its instant.</summary>
    public static bool IsOverdue(DateOnly? date, int? timeMinutes, DateTime utcNow, TimeZoneInfo zone) =>
        date.HasValue && utcNow > EffectiveUtc(date.Value, timeMinutes, zone);

    public static bool IsDueToday(DateOnly? date, DateTime utcNow, TimeZoneInfo zone) =>
        date.HasValue && date.Value == Today(utcNow, zone);

    public static bool IsDueTomorrow(DateOnly? date, DateTime utcNow, TimeZoneInfo zone) =>
        date.HasValue && date.Value == Today(utcNow, zone).AddDays(1);

    /// <summary>
    /// The deadline chip. Precedence: done; no deadline; overdue with yesterday's date ("I går");
    /// overdue; due today; future.
    /// </summary>
    public static AdhocDeadlineState State(DateOnly? date, int? timeMinutes, bool done, DateTime utcNow, TimeZoneInfo zone)
    {
        if (done)
        {
            return AdhocDeadlineState.Done;
        }

        if (!date.HasValue)
        {
            return AdhocDeadlineState.None;
        }

        var today = Today(utcNow, zone);
        if (IsOverdue(date, timeMinutes, utcNow, zone))
        {
            return date.Value == today.AddDays(-1) ? AdhocDeadlineState.Yesterday : AdhocDeadlineState.Overdue;
        }

        return date.Value == today ? AdhocDeadlineState.Today : AdhocDeadlineState.Future;
    }

    private static DateOnly LocalDate(DateTime utc, TimeZoneInfo zone) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone));

    // ConvertTimeToUtc throws on a local time that does not exist and reads one that exists twice as
    // standard time.
    private static DateTime LocalToUtc(DateTime local, TimeZoneInfo zone)
    {
        local = DateTime.SpecifyKind(local, DateTimeKind.Unspecified);
        if (zone.IsInvalidTime(local))
        {
            local += DaylightDelta(local, zone);
        }

        return TimeZoneInfo.ConvertTimeToUtc(local, zone);
    }

    private static TimeSpan DaylightDelta(DateTime local, TimeZoneInfo zone)
    {
        var rule = zone.GetAdjustmentRules()
            .FirstOrDefault(r => r.DateStart <= local.Date && local.Date <= r.DateEnd);
        return rule != null && rule.DaylightDelta > TimeSpan.Zero ? rule.DaylightDelta : TimeSpan.FromHours(1);
    }
}
