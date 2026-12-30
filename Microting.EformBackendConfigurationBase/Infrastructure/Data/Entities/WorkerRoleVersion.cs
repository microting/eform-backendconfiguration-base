// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

// PnBase.MapVersion copies WorkerRole into this type by property name; the names must match WorkerRole's.
public class WorkerRoleVersion : PnBase
{
    public int WorkerRoleId { get; set; }

    [Required]
    [StringLength(50)]
    public string Key { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int SortOrder { get; set; }

    public bool IsLeader { get; set; }
}
