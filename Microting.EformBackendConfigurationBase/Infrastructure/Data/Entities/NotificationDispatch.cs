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

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Enum;

/// <summary>
/// One push notification sent to one worker site's devices: what was sent, how many devices were
/// targeted and what Firebase answered. "Success" means accepted by Firebase, never delivered.
/// Write it through <see cref="Helpers.NotificationSendLog"/>, once per send, after the token loop.
/// <para>
/// Deliberately NOT a <see cref="PnBase"/>, like <see cref="TaskChangeFeedEntry"/> and
/// <see cref="TaskNotification"/>: the rows are append-only, never updated, and physically deleted
/// after one year by <see cref="Helpers.NotificationSendLogRetention"/> (approved exception to the
/// soft-delete rule, for the send-log tables only). No Version table.
/// </para>
/// Ids, counters and error codes, plus a snapshot of the visible title and body the worker was shown
/// (cut to the column length), so the admin list can name a push after its subject is edited or
/// deleted. Never an FCM token or the data payload. All times are UTC.
/// </summary>
public class NotificationDispatch
{
    public long Id { get; set; }

    /// <summary>When the send finished (UTC).</summary>
    public DateTime DispatchedAtUtc { get; set; }

    public NotificationDispatchKind Kind { get; set; }

    public NotificationSender Sender { get; set; }

    /// <summary>The DeviceTokens.AppId the send targeted (e.g. <c>eform</c>, <c>halebid</c>): it names
    /// the Firebase project.</summary>
    [Required]
    [StringLength(32)]
    public string AppId { get; set; }

    /// <summary>SDK Site.Id of the worker whose devices were targeted.</summary>
    public int SdkSiteId { get; set; }

    /// <summary>The TaskNotifications row sent, for task reminders. No FK: that row is deleted after
    /// 30 days, this one after a year.</summary>
    public long? TaskNotificationId { get; set; }

    public int? PropertyId { get; set; }

    /// <summary>The task (hub/gRPC event_id), when the push is about one.</summary>
    public int? AreaRulePlanningId { get; set; }

    /// <summary>The occurrence's day in the property's time zone, <c>yyyy-MM-dd</c>.</summary>
    [StringLength(10)]
    public string PlanDayKey { get; set; }

    public DateTime? PlannedStartUtc { get; set; }

    /// <summary>Tokens targeted; 0 when the site had no usable device.</summary>
    public int DeviceCount { get; set; }

    /// <summary>Tokens Firebase accepted.</summary>
    public int SuccessCount { get; set; }

    /// <summary>Tokens Firebase rejected, plus tokens lost in a whole-call failure. Devices never tried
    /// are <c>DeviceCount - SuccessCount - FailureCount</c>.</summary>
    public int FailureCount { get; set; }

    /// <summary>Tokens this send soft-deleted.</summary>
    public int PrunedCount { get; set; }

    /// <summary>The send's first error code (kebab-case, as TaskNotifications.LastError). Never a token
    /// or message text.</summary>
    [StringLength(64)]
    public string ErrorCode { get; set; }

    /// <summary>The notification title as pushed; null for a row written before 11.0.9 or by a sender
    /// that gives none.</summary>
    [StringLength(255)]
    public string Title { get; set; }

    /// <summary>The notification body as pushed, cut to the column length.</summary>
    [StringLength(500)]
    public string Body { get; set; }

    /// <summary>What <see cref="SubjectId"/> points at; null when the push is about no single entity.</summary>
    public NotificationDispatchSubjectType? SubjectType { get; set; }

    /// <summary>The id of the entity the push is about. No FK: the log outlives it.</summary>
    public int? SubjectId { get; set; }

    /// <summary>One row per device that failed or was pruned; none for successes.</summary>
    public List<NotificationDispatchDeviceFailure> DeviceFailures { get; set; } = new();
}
