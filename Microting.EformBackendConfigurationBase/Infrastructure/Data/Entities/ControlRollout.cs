// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// A rollout of a control set to properties. DefaultWorkerTagId is the worker group used where a property
// names none; LastRunId is a loose key to the latest ControlRolloutRun.
public class ControlRollout : PnBase
{
    public int ControlSetId { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public DateTime DefaultStartDate { get; set; }

    public int DefaultWorkerTagId { get; set; }

    public double StartHour { get; set; }

    public double Duration { get; set; }

    public int? LastRunId { get; set; }

    public virtual ICollection<ControlRolloutProperty> Properties { get; set; } = new List<ControlRolloutProperty>();
}
