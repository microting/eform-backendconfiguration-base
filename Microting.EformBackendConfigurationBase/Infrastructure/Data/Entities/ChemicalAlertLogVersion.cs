// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using Enum;

public class ChemicalAlertLogVersion : PnBase
{
    public int ChemicalAlertLogId { get; set; }
    public int PlacementId { get; set; }
    public ChemicalAlertThresholdEnum Threshold { get; set; }
    public ChemicalDeadlineKindEnum? DeadlineKind { get; set; }
    public int? Status { get; set; }
    public ChemicalAlertChannelEnum Channel { get; set; }
    public DateTime SentAt { get; set; }
}
