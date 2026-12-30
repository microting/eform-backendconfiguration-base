// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;

// A rollout's plan for one task (set row): its start date and worker group, and for Miljøtilsyn the template
// chosen for all properties (null: the set row's own) or NoTemplate. One row per (ControlRolloutId,
// ControlSetTemplateId). WorkerTagId and ControlTemplateId are loose keys; WorkerTagId null is the rollout's default,
// 0 is unassigned.
public class ControlRolloutTemplate : PnBase
{
    public int ControlRolloutId { get; set; }

    public int ControlSetTemplateId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? StartDate { get; set; }

    public int? WorkerTagId { get; set; }

    public int? ControlTemplateId { get; set; }

    public bool NoTemplate { get; set; }
}
