// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Enum;

// Adhoc notification outbox (spec §15); no Version table. AdhocTaskId has no FK (spec §4.4), so a
// row outlives a purged task. Times are UTC. DedupeKey is unique.
public class AdhocNotification : PnBase
{
    public AdhocNotificationType Type { get; set; }

    public int AdhocTaskId { get; set; }

    public int? RecipientSiteId { get; set; }

    public int? RecipientUserId { get; set; }

    public AdhocNotificationChannel Channel { get; set; }

    public string PayloadJson { get; set; }

    public AdhocNotificationStatus Status { get; set; }

    public int Attempts { get; set; }

    public DateTime NextAttemptAt { get; set; }

    public DateTime? SentAt { get; set; }

    [StringLength(500)]
    public string LastError { get; set; }

    [StringLength(128)]
    public string DedupeKey { get; set; }
}
