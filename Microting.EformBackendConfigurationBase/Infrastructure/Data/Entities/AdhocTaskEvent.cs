// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

// The history of a task (spec §14). Append-only, so no Version table. OccurredAt is UTC.
// PayloadJson is camelCase JSON whose shape depends on Type (spec §4.4).
public class AdhocTaskEvent : PnBase
{
    public int AdhocTaskId { get; set; }

    [ForeignKey("AdhocTaskId")]
    public virtual AdhocTaskEntity AdhocTask { get; set; }

    public AdhocEventType Type { get; set; }

    public AdhocActorKind ActorKind { get; set; }

    public int? ActorSiteId { get; set; }

    public int? ActorUserId { get; set; }

    [StringLength(250)]
    public string ActorName { get; set; }

    public DateTime OccurredAt { get; set; }

    public AdhocChannel Channel { get; set; }

    public string PayloadJson { get; set; }

    // Idempotency key of the app op that wrote the event; unique per task, NULLs allowed.
    [StringLength(64)]
    public string ClientRequestId { get; set; }

    // Reserved for phase 4.
    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public double? AccuracyMeters { get; set; }
}
