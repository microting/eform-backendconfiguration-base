// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

public class ControlRolloutVersion : PnBase
{
    public int ControlRolloutId { get; set; }

    public int ControlSetId { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public DateTime DefaultStartDate { get; set; }

    public int DefaultWorkerTagId { get; set; }

    public double StartHour { get; set; }

    public double Duration { get; set; }

    public int? LastRunId { get; set; }
}
