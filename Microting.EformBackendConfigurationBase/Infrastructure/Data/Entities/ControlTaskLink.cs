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

// The task a rollout made for one template on one property and place: one row per (PropertyId,
// ControlTemplateId, LocationKey, Part, Generation). LocationKey is the PropertyLocationId, or 0 for the property
// itself; a closed control's next one is the next Generation. AreaRulePlanningId and ItemPlanningId are loose
// keys to the task; the Written* columns are what was last written to it. PropertyId, ControlTemplateId,
// PropertyLocationId and LastRunId are loose keys. PlannedStartDate is the start date the admin planned (null: none
// yet, Start is blocked); the inactive task's own start date stays filled until Start writes this one.
public class ControlTaskLink : PnBase
{
    public int ControlRolloutId { get; set; }

    public int PropertyId { get; set; }

    public int ControlTemplateId { get; set; }

    public int? PropertyLocationId { get; set; }

    public int LocationKey { get; set; }

    public ControlTaskPart Part { get; set; }

    public int Generation { get; set; }

    public int AreaRulePlanningId { get; set; }

    public int ItemPlanningId { get; set; }

    public ControlState State { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int WrittenCheckListId { get; set; }

    [Required]
    [StringLength(250)]
    public string WrittenName { get; set; }

    public int WrittenRepeatType { get; set; }

    public int WrittenRepeatEvery { get; set; }

    public int WrittenWorkerTagId { get; set; }

    public int? LastRunId { get; set; }

    public ControlChange LastChange { get; set; }

    [StringLength(1000)]
    public string PendingChange { get; set; }

    [Column(TypeName = "date")]
    public DateTime? PlannedStartDate { get; set; }
}
