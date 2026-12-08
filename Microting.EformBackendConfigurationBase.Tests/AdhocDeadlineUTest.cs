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
using System.Globalization;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using NUnit.Framework;

// Deadlines are tenant-local wall-clock (DeadlineDate + DeadlineTimeMinutes); instants are UTC.
[TestFixture]
public class AdhocDeadlineUTest
{
    private static readonly TimeZoneInfo Cph = AdhocTimeZone.Resolve(null);

    private static DateTime Utc(int y, int m, int d, int h, int mi) => new(y, m, d, h, mi, 0, DateTimeKind.Utc);

    private static DateTime ParseUtc(string value) =>
        DateTime.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal);

    [TestCase(2026, 1, 15, null, "2026-01-15T22:59:59Z")] // winter, end of day
    [TestCase(2026, 7, 15, null, "2026-07-15T21:59:59Z")] // summer, end of day
    [TestCase(2026, 7, 15, 480, "2026-07-15T06:00:00Z")] // 08:00 local
    public void EffectiveUtc_IsLocalWallClockInUtc(int y, int m, int d, int? minutes, string expected)
    {
        var result = AdhocDeadline.EffectiveUtc(new DateOnly(y, m, d), minutes, Cph);

        Assert.That(result, Is.EqualTo(ParseUtc(expected)));
        Assert.That(result.Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    // 02:30 on 29 March 2026 does not exist (02:00 CET -> 03:00 CEST): moved forward to 03:30 CEST.
    [Test]
    public void EffectiveUtc_OnDstTransitions_SpringGap_MovesForward()
        => Assert.That(AdhocDeadline.EffectiveUtc(new DateOnly(2026, 3, 29), 150, Cph), Is.EqualTo(Utc(2026, 3, 29, 1, 30)));

    // 02:30 on 25 October 2026 exists twice: the standard-time (CET) reading.
    [Test]
    public void EffectiveUtc_OnDstTransitions_AutumnOverlap_IsStandardTime()
        => Assert.That(AdhocDeadline.EffectiveUtc(new DateOnly(2026, 10, 25), 150, Cph), Is.EqualTo(Utc(2026, 10, 25, 1, 30)));

    [TestCase(-1)]
    [TestCase(1440)]
    public void EffectiveUtc_MinutesOutOfRange_Throws(int minutes)
        => Assert.That(() => AdhocDeadline.EffectiveUtc(new DateOnly(2026, 1, 1), minutes, Cph),
            Throws.InstanceOf<ArgumentOutOfRangeException>());

    [TestCase(2026, 12, 9, "2026-12-08T23:00:00Z")]
    [TestCase(2026, 7, 9, "2026-07-08T22:00:00Z")]
    public void LegacyDeadlineUtc_IsLocalMidnight(int y, int m, int d, string expected)
    {
        var result = AdhocDeadline.LegacyDeadlineUtc(new DateOnly(y, m, d), Cph);

        Assert.That(result, Is.EqualTo(ParseUtc(expected)));
        Assert.That(result.Kind, Is.EqualTo(DateTimeKind.Utc));
    }

    [TestCase("2026-12-09T00:00:00", 2026, 12, 9)] // web wall-clock with literal Z
    [TestCase("2026-12-08T23:00:00", 2026, 12, 9)] // LegacyDeadlineUtc output, winter
    [TestCase("2026-07-08T22:00:00", 2026, 7, 9)] // LegacyDeadlineUtc output, summer
    [TestCase("2026-07-09T10:15:00", 2026, 7, 9)] // app UTC instant
    public void FromLegacy_FollowsTheMidnightHeuristic(string deadline, int y, int m, int d)
    {
        var value = DateTime.Parse(deadline, CultureInfo.InvariantCulture);

        Assert.That(AdhocDeadline.FromLegacy(value, Cph), Is.EqualTo(new DateOnly(y, m, d)));
    }

    [Test]
    public void FromLegacy_RoundTripsLegacyDeadlineUtc_EveryDayOf2026()
    {
        for (var day = new DateOnly(2026, 1, 1); day.Year == 2026; day = day.AddDays(1))
        {
            Assert.That(AdhocDeadline.FromLegacy(AdhocDeadline.LegacyDeadlineUtc(day, Cph), Cph), Is.EqualTo(day), day.ToString("O"));
        }
    }

    // now = 2026-12-08T10:00Z (11:00 local)
    [TestCase(null, null, false, AdhocDeadlineState.None)]
    [TestCase("2026-12-07", null, false, AdhocDeadlineState.Yesterday)]
    [TestCase("2026-12-06", null, false, AdhocDeadlineState.Overdue)]
    [TestCase("2026-12-08", null, false, AdhocDeadlineState.Today)]
    [TestCase("2026-12-08", 480, false, AdhocDeadlineState.Overdue)] // 08:00 passed
    [TestCase("2026-12-08", 720, false, AdhocDeadlineState.Today)]
    [TestCase("2026-12-09", null, false, AdhocDeadlineState.Future)]
    [TestCase("2026-12-06", null, true, AdhocDeadlineState.Done)]
    [TestCase(null, null, true, AdhocDeadlineState.Done)]
    public void State_CoversEveryChip(string date, int? minutes, bool done, AdhocDeadlineState expected)
    {
        DateOnly? deadlineDate = date == null ? null : DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);

        Assert.That(AdhocDeadline.State(deadlineDate, minutes, done, Utc(2026, 12, 8, 10, 0), Cph), Is.EqualTo(expected));
    }

    [Test]
    public void State_JustAfterLocalMidnight_UsesTenantDate()
    {
        // 2026-12-08T23:30Z = 2026-12-09 00:30 in Copenhagen
        var now = Utc(2026, 12, 8, 23, 30);

        Assert.That(AdhocDeadline.State(new DateOnly(2026, 12, 8), null, false, now, Cph), Is.EqualTo(AdhocDeadlineState.Yesterday));
        Assert.That(AdhocDeadline.State(new DateOnly(2026, 12, 9), null, false, now, Cph), Is.EqualTo(AdhocDeadlineState.Today));
    }

    [Test]
    public void IsDueTomorrow_And_IsDueToday_UseTenantDate()
    {
        var now = Utc(2026, 12, 8, 23, 30);

        Assert.Multiple(() =>
        {
            Assert.That(AdhocDeadline.Today(now, Cph), Is.EqualTo(new DateOnly(2026, 12, 9)));
            Assert.That(AdhocDeadline.IsDueToday(new DateOnly(2026, 12, 9), now, Cph), Is.True);
            Assert.That(AdhocDeadline.IsDueTomorrow(new DateOnly(2026, 12, 10), now, Cph), Is.True);
            Assert.That(AdhocDeadline.IsDueToday(new DateOnly(2026, 12, 8), now, Cph), Is.False);
            Assert.That(AdhocDeadline.IsDueToday(null, now, Cph), Is.False);
            Assert.That(AdhocDeadline.IsDueTomorrow(null, now, Cph), Is.False);
        });
    }

    [Test]
    public void IsOverdue_IsStrictlyAfterTheEffectiveInstant()
    {
        var date = new DateOnly(2026, 12, 8);
        var deadline = AdhocDeadline.EffectiveUtc(date, 480, Cph);

        Assert.Multiple(() =>
        {
            Assert.That(AdhocDeadline.IsOverdue(date, 480, deadline, Cph), Is.False, "at the instant");
            Assert.That(AdhocDeadline.IsOverdue(date, 480, deadline.AddSeconds(1), Cph), Is.True, "after the instant");
            Assert.That(AdhocDeadline.IsOverdue(null, null, deadline, Cph), Is.False, "no deadline");
        });
    }
}
