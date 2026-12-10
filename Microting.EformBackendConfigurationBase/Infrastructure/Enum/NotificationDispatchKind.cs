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
