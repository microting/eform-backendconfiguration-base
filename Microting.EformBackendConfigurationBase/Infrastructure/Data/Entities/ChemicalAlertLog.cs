// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

/// <summary>One sent alert (push or digest e-mail); the dedupe source for the alert jobs.</summary>
public class ChemicalAlertLog : PnBase
{
    public int PlacementId { get; set; }

    [ForeignKey("PlacementId")]
    public virtual ChemicalPlacement Placement { get; set; }

    public ChemicalAlertThresholdEnum Threshold { get; set; }

    public ChemicalDeadlineKindEnum? DeadlineKind { get; set; }

    /// <summary>BMD status that triggered a StatusChanged alert.</summary>
    public int? Status { get; set; }

    public ChemicalAlertChannelEnum Channel { get; set; }

    public DateTime SentAt { get; set; }
}
