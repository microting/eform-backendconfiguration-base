/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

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
