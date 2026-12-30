// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

// The Adhoc M6 enums (spec §4.1), stored as int. They live here and not under
// Infrastructure.Data.Entities: PnBase.MapVersion skips every property whose type is in that
// namespace, so an enum there would never reach the *Versions row.

/// <summary>
/// Status of an Adhoc task. The numbers are persisted: never renumber or reuse a value; add new
/// values at the end. The legacy Completed/Archived booleans are kept in sync (see AdhocTaskStatuses).
/// </summary>
public enum AdhocTaskStatus
{
    /// <summary>Invalid; a row with 0 was written without a status.</summary>
    Unspecified = 0,

    /// <summary>"fordel": submitted, waiting for a leader to dispatch it.</summary>
    ToDistribute = 1,

    /// <summary>"ny". The database default and the backfill for open tasks.</summary>
    New = 2,

    /// <summary>"igang".</summary>
    InProgress = 3,

    /// <summary>"udf".</summary>
    Done = 4,

    /// <summary>"ark".</summary>
    Archived = 5
}

/// <summary>Who did something. The numbers are persisted: never renumber or reuse a value.</summary>
public enum AdhocActorKind
{
    /// <summary>A worker (SDK site).</summary>
    Worker = 0,

    /// <summary>An eForm user on the web, without a site.</summary>
    User = 1,

    /// <summary>The system (a job, a migration).</summary>
    System = 2
}

/// <summary>Where a task came from. The numbers are persisted: never renumber or reuse a value.</summary>
public enum AdhocTaskSource
{
    /// <summary>Not known (rows from before AddAdhocM6Schema).</summary>
    Unknown = 0,

    App = 1,

    Web = 2,

    /// <summary>The legacy task management module.</summary>
    Legacy = 3,

    Control = 4
}

/// <summary>The channel an event came through. The numbers are persisted: never renumber or reuse a value.</summary>
public enum AdhocChannel
{
    Web = 0,

    App = 1,

    System = 2
}

/// <summary>Type of an AdhocTaskEvents row. The numbers are persisted: never renumber or reuse a value.</summary>
public enum AdhocEventType
{
    Created = 1,
    Submitted = 2,
    Edited = 3,
    Dispatched = 4,
    Redispatched = 5,
    Reassigned = 6,
    Started = 7,
    Completed = 8,
    Uncompleted = 9,
    Archived = 10,
    Restored = 11,
    Deleted = 12,
    Seen = 13,
    MovedToFolder = 14,
    PhotoAdded = 15,
    PhotoRemoved = 16,
    RuleApplied = 17
}

/// <summary>Type of an AdhocNotifications row. The numbers are persisted: never renumber or reuse a value.</summary>
public enum AdhocNotificationType
{
    Assigned = 1,
    Resent = 2,
    CompletedToCreator = 3,
    SubmittedToLeaders = 4,
    Comment = 5,
    Overdue = 6
}

/// <summary>Delivery state of an AdhocNotifications row. The numbers are persisted: never renumber or reuse a value.</summary>
public enum AdhocNotificationStatus
{
    Pending = 0,
    Sent = 1,
    Failed = 2,
    Skipped = 3
}

/// <summary>Delivery channel of an AdhocNotifications row. The numbers are persisted: never renumber or reuse a value.</summary>
public enum AdhocNotificationChannel
{
    Push = 0,
    Email = 1
}

/// <summary>
/// A notification category a person can switch off (UserNotificationPreferences). The numbers equal the
/// settings.proto NotificationCategory values: never renumber or reuse a value.
/// </summary>
public enum AdhocNotificationCategory
{
    /// <summary>Assigned, sent again, and submitted to leaders (proto TASK_ASSIGNED, "Ny opgave").</summary>
    NewTask = 1,

    /// <summary>A comment on a task (proto TASK_COMMENTED).</summary>
    Comment = 2,

    /// <summary>Completed, to the creator (proto TASK_COMPLETED).</summary>
    Completed = 3,

    /// <summary>The one push when a deadline has passed (proto TASK_OVERDUE).</summary>
    Overdue = 4
}

/// <summary>
/// How a web user without the Adhoc app hears about tasks submitted to distribution. The numbers are
/// persisted: never renumber or reuse a value.
/// </summary>
public enum AdhocEmailMode
{
    None = 0,
    PerEvent = 1,
    DailySummary = 2
}

/// <summary>
/// The deadline chip of a task (see AdhocDeadline.State); the plugin sends it lower-cased as the REST
/// deadlineState. Not stored today, but the numbers are fixed anyway: never renumber or reuse a value.
/// </summary>
public enum AdhocDeadlineState
{
    None = 0,
    Overdue = 1,
    Yesterday = 2,
    Today = 3,
    Future = 4,
    Done = 5
}
