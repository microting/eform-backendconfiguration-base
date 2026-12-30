// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Enum;

/// <summary>
/// Silent data pushes (<see cref="NotificationDispatchKind.CalendarChangeSilent"/>), counted per UTC
/// day, worker site, kind and app instead of one row per send: there are many and they show nothing.
/// Incremented in place by <see cref="Helpers.NotificationSendLog"/>; physically deleted after one
/// year (see <see cref="NotificationDispatch"/>). Not a <see cref="PnBase"/>.
/// </summary>
public class SilentPushDailyCount
{
    public long Id { get; set; }

    /// <summary>The UTC day the pushes were sent.</summary>
    public DateOnly DayUtc { get; set; }

    public int SdkSiteId { get; set; }

    public NotificationDispatchKind Kind { get; set; }

    [Required]
    [StringLength(32)]
    public string AppId { get; set; }

    /// <summary>Sends counted in this row.</summary>
    public int DispatchCount { get; set; }

    public int DeviceCount { get; set; }

    public int SuccessCount { get; set; }

    public int FailureCount { get; set; }

    public int PrunedCount { get; set; }

    /// <summary>The last increment (UTC).</summary>
    public DateTime UpdatedAtUtc { get; set; }
}
