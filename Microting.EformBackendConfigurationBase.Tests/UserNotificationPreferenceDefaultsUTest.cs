// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Linq;
using Infrastructure.Data.Entities;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using NUnit.Framework;

// No database: the defaults class and its mapping only.
[TestFixture]
public class UserNotificationPreferenceDefaultsUTest
{
    [Test]
    public void Defaults_AreTheOwnersValues()
    {
        var row = UserNotificationPreferenceDefaults.ForSite(5, "adhoc");

        Assert.That(row.SdkSiteId, Is.EqualTo(5));
        Assert.That(row.AppId, Is.EqualTo("adhoc"));
        Assert.That(row.EformUserId, Is.Null);
        Assert.That(row.QuietHoursEnabled, Is.True);
        Assert.That(row.QuietStartMinutes, Is.EqualTo(21 * 60));
        Assert.That(row.QuietEndMinutes, Is.EqualTo(7 * 60));
        Assert.That(new[] { row.NewTaskEnabled, row.CommentEnabled, row.CompletedEnabled, row.OverdueEnabled }, Is.All.True);
        Assert.That(row.GpsOnCompletion, Is.False);
        Assert.That(row.EmailMode, Is.EqualTo(AdhocEmailMode.DailySummary));
        Assert.That(UserNotificationPreferenceDefaults.DailySummaryMinutes, Is.EqualTo(7 * 60));

        var user = UserNotificationPreferenceDefaults.ForUser(9);
        Assert.That(user.EformUserId, Is.EqualTo(9));
        Assert.That(user.SdkSiteId, Is.Null);
        Assert.That(user.AppId, Is.Null);
    }

    [TestCase(AdhocNotificationType.Assigned, AdhocNotificationCategory.NewTask)]
    [TestCase(AdhocNotificationType.Resent, AdhocNotificationCategory.NewTask)]
    [TestCase(AdhocNotificationType.SubmittedToLeaders, AdhocNotificationCategory.NewTask)]
    [TestCase(AdhocNotificationType.Comment, AdhocNotificationCategory.Comment)]
    [TestCase(AdhocNotificationType.CompletedToCreator, AdhocNotificationCategory.Completed)]
    [TestCase(AdhocNotificationType.Overdue, AdhocNotificationCategory.Overdue)]
    public void CategoryOf_MapsEveryType(AdhocNotificationType type, AdhocNotificationCategory expected) =>
        Assert.That(UserNotificationPreferenceDefaults.CategoryOf(type), Is.EqualTo(expected));

    /// <summary>A seventh notification type fails here until it gets a category and a case above.</summary>
    [Test]
    public void NotificationTypes_AreTheSixAbove() =>
        Assert.That(Enum.GetValues<AdhocNotificationType>(), Has.Length.EqualTo(6));

    [Test]
    public void Categories_EqualTheProtoNumbers()
    {
        Assert.That(Enum.GetValues<AdhocNotificationCategory>().Select(c => (int)c), Is.EqualTo(new[] { 1, 2, 3, 4 }));
    }

    [Test]
    public void Allows_EveryTypeWithTheDefaults()
    {
        var prefs = UserNotificationPreferenceDefaults.ForSite(1, "adhoc");
        Assert.That(Enum.GetValues<AdhocNotificationType>().Where(t => !UserNotificationPreferenceDefaults.Allows(prefs, t)),
            Is.Empty);
    }

    // Each switch silences exactly the types of its category.
    [TestCase(nameof(UserNotificationPreference.NewTaskEnabled),
        new[] { AdhocNotificationType.Assigned, AdhocNotificationType.Resent, AdhocNotificationType.SubmittedToLeaders })]
    [TestCase(nameof(UserNotificationPreference.CommentEnabled), new[] { AdhocNotificationType.Comment })]
    [TestCase(nameof(UserNotificationPreference.CompletedEnabled), new[] { AdhocNotificationType.CompletedToCreator })]
    [TestCase(nameof(UserNotificationPreference.OverdueEnabled), new[] { AdhocNotificationType.Overdue })]
    public void Allows_RespectsEachSwitch(string switchName, AdhocNotificationType[] silenced)
    {
        var prefs = UserNotificationPreferenceDefaults.ForSite(1, "adhoc");
        typeof(UserNotificationPreference).GetProperty(switchName).SetValue(prefs, false);

        Assert.That(Enum.GetValues<AdhocNotificationType>().Where(t => !UserNotificationPreferenceDefaults.Allows(prefs, t)),
            Is.EquivalentTo(silenced));
    }
}
