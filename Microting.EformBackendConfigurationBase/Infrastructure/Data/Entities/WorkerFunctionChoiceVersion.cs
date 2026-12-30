// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

// PnBase.MapVersion copies WorkerFunctionChoice into this type by property name; the names must match
// WorkerFunctionChoice's.
public class WorkerFunctionChoiceVersion : PnBase
{
    public int WorkerFunctionChoiceId { get; set; }

    public int SiteId { get; set; }

    [Required]
    [StringLength(32)]
    public string Function { get; set; }

    public bool Enabled { get; set; }
}
