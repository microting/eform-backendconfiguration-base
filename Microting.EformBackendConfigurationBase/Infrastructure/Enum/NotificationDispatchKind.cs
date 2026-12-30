// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

/// <summary>
/// What a logged push notification was (NotificationDispatches.Kind and SilentPushDailyCounts.Kind),
/// stored as tinyint unsigned. The numbers are persisted: never renumber or reuse a value; add new
/// kinds at the end. Every sender has its own kind. 0 is deliberately unused, so a row written without a kind is
/// visible as an error.
/// </summary>
public enum NotificationDispatchKind : byte
{
    /// <summary>Service TaskReminderDeliverer: a visible reminder before a task's start (<c>task_due</c>).</summary>
    TaskReminder = 1,

    /// <summary>Service TaskReminderDeliverer: the silent withdraw of a sent reminder (<c>task_withdrawn</c>).</summary>
    TaskReminderWithdraw = 2,

    /// <summary>
    /// Plugin PushNotificationService via CalendarChangeNotifier: a silent data push
    /// (<c>calendar_changed</c>). Counted per day in SilentPushDailyCounts, never a dispatch row.
    /// </summary>
    CalendarChangeSilent = 3,

    /// <summary>Plugin TailBitePushSender via TailBiteOutbreakNotifier: an outbreak alert (halebid app).</summary>
    TailBiteOutbreak = 4,

    /// <summary>Service AdhocReminderJob: an adhoc task reminder (adhoc app).</summary>
    AdhocReminder = 5,

    /// <summary>Service TailBiteDailyJob: the daily follow-up reminder (<c>tailbite_action</c>, halebid app).</summary>
    TailBiteDailyReminder = 6,

    /// <summary>Service ChemicalPushSender: an alert for one product (<c>chemical_alert</c>, chemistry app).</summary>
    ChemicalAlert = 7,

    /// <summary>Service ChemicalPushSender: a per-property summary of several products (<c>chemical_alert_summary</c>, chemistry app).</summary>
    ChemicalAlertSummary = 8
}
