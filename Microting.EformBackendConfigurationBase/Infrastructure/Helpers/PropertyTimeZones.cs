// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

// The tests check the built-in fallback zone directly.
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Microting.EformBackendConfigurationBase.Tests")]

namespace Microting.EformBackendConfigurationBase.Infrastructure.Helpers;

using System;

/// <summary>
/// The time zone of a property (<c>Property.TimeZone</c>, an IANA id). Null, empty or unknown means
/// <see cref="Default"/>, which is every property today.
/// </summary>
public static class PropertyTimeZones
{
    public const string Default = "Europe/Copenhagen";

    private static readonly Lazy<TimeZoneInfo> DefaultZone = new(() => Find(Default) ?? BuiltInCopenhagen());

    /// <summary>
    /// The zone for <paramref name="timeZoneId"/>, or the <see cref="Default"/> zone for null, empty
    /// or unknown ids. Never throws. If the host has no time zone data, the default falls back to a
    /// built-in CET/CEST rule.
    /// </summary>
    public static TimeZoneInfo Resolve(string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId) || timeZoneId == Default)
        {
            return DefaultZone.Value;
        }

        return Find(timeZoneId) ?? DefaultZone.Value;
    }

    private static TimeZoneInfo Find(string id)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(id);
        }
        catch (TimeZoneNotFoundException)
        {
            return null;
        }
        catch (InvalidTimeZoneException)
        {
            return null;
        }
    }

    /// <summary>CET (UTC+1) / CEST (UTC+2): summer time from the last Sunday of March 02:00 to the
    /// last Sunday of October 03:00 local time (EU rule since 1996).</summary>
    internal static TimeZoneInfo BuiltInCopenhagen()
    {
        var rule = TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(
            DateTime.MinValue.Date,
            DateTime.MaxValue.Date,
            TimeSpan.FromHours(1),
            TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 2, 0, 0), 3, 5, DayOfWeek.Sunday),
            TimeZoneInfo.TransitionTime.CreateFloatingDateRule(new DateTime(1, 1, 1, 3, 0, 0), 10, 5, DayOfWeek.Sunday));
        return TimeZoneInfo.CreateCustomTimeZone(
            Default, TimeSpan.FromHours(1), Default, "CET", "CEST", [rule]);
    }
}
