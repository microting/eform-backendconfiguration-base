// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Const;

// One consequence of an answer on one round: one row per (MicrotingSdkCaseId, FieldId, FieldRuleId), the
// idempotency guard. FieldRuleId 0 is a deviation registered by the office. RemindOn is the reminder's date;
// AdhocTaskId is the follow-up made for the hit. LogbookEntryId is set on a logbook hit, which has
// ControlTaskLinkId 0 and ComplianceId 0. Every id is a loose key (SDK, Adhoc, Compliance and logbook rows).
public class ControlRuleHit : PnBase
{
    public int ControlTaskLinkId { get; set; }

    public int PropertyId { get; set; }

    public int ComplianceId { get; set; }

    public int MicrotingSdkCaseId { get; set; }

    public int FieldId { get; set; }

    public int FieldRuleId { get; set; }

    public FieldRuleAction Action { get; set; }

    public ControlHitSource Source { get; set; }

    public bool EvidenceMissing { get; set; }

    public int? AdhocTaskId { get; set; }

    public int? LogbookEntryId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? RemindOn { get; set; }

    [StringLength(1000)]
    public string Text { get; set; }
}
