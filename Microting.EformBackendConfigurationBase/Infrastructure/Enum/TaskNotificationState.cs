// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

/// <summary>
/// State of a TaskNotification row, stored as tinyint unsigned. The numbers are persisted: never
/// renumber or reuse a value; add new states at the end. 0 is deliberately unused, so a row written
/// without a state is visible as an error. See TaskNotificationOutbox for the transitions.
/// </summary>
public enum TaskNotificationState : byte
{
    /// <summary>Planned; the deliverer sends it once NextAttemptAtUtc has passed.</summary>
    Pending = 1,

    /// <summary>Claimed by a deliverer for sending, until LeaseUntilUtc.</summary>
    Sending = 2,

    /// <summary>Sent (FCM accepted it, or the site had no token).</summary>
    Sent = 3,

    /// <summary>Sent, then no longer wanted; the deliverer sends a withdraw.</summary>
    WithdrawPending = 4,

    /// <summary>Claimed by a deliverer for withdrawing, until LeaseUntilUtc.</summary>
    Withdrawing = 5,

    /// <summary>The withdraw was sent.</summary>
    Withdrawn = 6,

    /// <summary>No longer wanted before it was sent; nothing was sent.</summary>
    Cancelled = 7,

    /// <summary>Not sent before the planned start; a reminder is never sent late.</summary>
    Expired = 8,

    /// <summary>Gave up (permanent error, or a withdraw that could not be delivered in time).</summary>
    Failed = 9
}
