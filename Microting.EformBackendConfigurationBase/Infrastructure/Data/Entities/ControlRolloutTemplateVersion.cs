// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;

public class ControlRolloutTemplateVersion : PnBase
{
    public int ControlRolloutTemplateId { get; set; }

    public int ControlRolloutId { get; set; }

    public int ControlSetTemplateId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? StartDate { get; set; }

    public int? WorkerTagId { get; set; }

    public int? ControlTemplateId { get; set; }

    public bool NoTemplate { get; set; }
}
