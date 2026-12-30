// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

public class TailBiteAssessmentActionVersion : PnBase
{
    public int AssessmentId { get; set; }
    public TailBiteFactor Factor { get; set; }
    [StringLength(1000)] public string Description { get; set; }
    public int ResponsibleSiteId { get; set; }
    public DateTime FollowUpDate { get; set; }
    public DateTime? DoneAt { get; set; }
    public int? DoneBySiteId { get; set; }
    public DateTime? WithdrawnAt { get; set; }
    [StringLength(1000)] public string WithdrawnReason { get; set; }
    public DateTime? LastReminderAt { get; set; }
    public int TailBiteAssessmentActionId { get; set; }
}
