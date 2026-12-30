// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

public class TailBiteRegistrationVersion : PnBase
{
    public int PropertyId { get; set; }
    public int SiteId { get; set; }
    public DateTime RegisteredAt { get; set; }
    public DateTime ReceivedAt { get; set; }
    public DateTime EffectiveAt { get; set; }
    public Guid ClientUuid { get; set; }
    [StringLength(2000)] public string Comment { get; set; }
    public DateTime? CancelledAt { get; set; }
    public int? CancelledBySiteId { get; set; }
    [StringLength(1000)] public string CancelReason { get; set; }
    public int? LegacyCaseId { get; set; }
    public string LegacyRawText { get; set; }
    public string LegacyRiskAnswers { get; set; }
    public int TailBiteRegistrationId { get; set; }
}
