// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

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
