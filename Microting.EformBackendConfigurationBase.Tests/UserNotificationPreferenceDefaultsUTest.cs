/*
The MIT License (MIT)

Copyright (c) 2007 - 2022 Microting A/S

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

    /// <summary>A seventh notification type fails here until it is given a category and a case above.</summary>
    [Test]
    public void CategoryOf_CoversEveryType()
    {
        Assert.That(Enum.GetValues<AdhocNotificationType>(), Has.Length.EqualTo(6));
        foreach (var type in Enum.GetValues<AdhocNotificationType>())
        {
            Assert.DoesNotThrow(() => UserNotificationPreferenceDefaults.CategoryOf(type), type.ToString());
        }
    }

    [Test]
    public void Categories_EqualTheProtoNumbers()
    {
        Assert.That(Enum.GetValues<AdhocNotificationCategory>().Select(c => (int)c), Is.EqualTo(new[] { 1, 2, 3, 4 }));
    }

    [Test]
    public void Allows_RespectsEachSwitch()
    {
        foreach (var type in Enum.GetValues<AdhocNotificationType>())
        {
            Assert.That(UserNotificationPreferenceDefaults.Allows(UserNotificationPreferenceDefaults.ForSite(1, "adhoc"), type), Is.True, type.ToString());
        }

        var prefs = UserNotificationPreferenceDefaults.ForSite(1, "adhoc");
        prefs.NewTaskEnabled = false;
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.Assigned), Is.False);
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.Resent), Is.False);
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.SubmittedToLeaders), Is.False);
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.Comment), Is.True);

        prefs = UserNotificationPreferenceDefaults.ForSite(1, "adhoc");
        prefs.CommentEnabled = false;
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.Comment), Is.False);
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.Assigned), Is.True);

        prefs = UserNotificationPreferenceDefaults.ForSite(1, "adhoc");
        prefs.CompletedEnabled = false;
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.CompletedToCreator), Is.False);
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.Overdue), Is.True);

        prefs = UserNotificationPreferenceDefaults.ForSite(1, "adhoc");
        prefs.OverdueEnabled = false;
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.Overdue), Is.False);
        Assert.That(UserNotificationPreferenceDefaults.Allows(prefs, AdhocNotificationType.CompletedToCreator), Is.True);
    }
}
