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
using Data.Entities;
using Enum;

/// <summary>
/// The one home of the per-person notification defaults (owner decision 2026-12-10): quiet hours on
/// 21:00-07:00, every category on, GPS on completion off, web leaders' e-mail as a daily summary at 07:00.
/// A person without a UserNotificationPreferences row gets these; the entity initialisers and the column
/// defaults use them too.
/// </summary>
public static class UserNotificationPreferenceDefaults
{
    public const bool QuietHoursEnabled = true;
    public const int QuietStartMinutes = 21 * 60;
    public const int QuietEndMinutes = 7 * 60;
    public const bool NewTaskEnabled = true;
    public const bool CommentEnabled = true;
    public const bool CompletedEnabled = true;
    public const bool OverdueEnabled = true;
    public const bool GpsOnCompletion = false;
    public const AdhocEmailMode EmailMode = AdhocEmailMode.DailySummary;

    /// <summary>Tenant wall-clock minute of the daily summary e-mail (07:00).</summary>
    public const int DailySummaryMinutes = 7 * 60;

    /// <summary>An unsaved worker-site row holding the defaults.</summary>
    public static UserNotificationPreference ForSite(int siteId, string appId) =>
        new() { SdkSiteId = siteId, AppId = appId };

    /// <summary>An unsaved web-user row holding the defaults.</summary>
    public static UserNotificationPreference ForUser(int userId) => new() { EformUserId = userId };

    /// <summary>The switch that governs a notification type.</summary>
    public static AdhocNotificationCategory CategoryOf(AdhocNotificationType type) => type switch
    {
        AdhocNotificationType.Assigned or AdhocNotificationType.Resent or AdhocNotificationType.SubmittedToLeaders
            => AdhocNotificationCategory.NewTask,
        AdhocNotificationType.Comment => AdhocNotificationCategory.Comment,
        AdhocNotificationType.CompletedToCreator => AdhocNotificationCategory.Completed,
        AdhocNotificationType.Overdue => AdhocNotificationCategory.Overdue,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "no notification category")
    };

    /// <summary>True when the category of <paramref name="type"/> is switched on.</summary>
    public static bool Allows(UserNotificationPreference prefs, AdhocNotificationType type) => CategoryOf(type) switch
    {
        AdhocNotificationCategory.NewTask => prefs.NewTaskEnabled,
        AdhocNotificationCategory.Comment => prefs.CommentEnabled,
        AdhocNotificationCategory.Completed => prefs.CompletedEnabled,
        AdhocNotificationCategory.Overdue => prefs.OverdueEnabled,
        // Unreachable: CategoryOf returns one of the four categories or throws.
        _ => true
    };
}
