// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

// A Medarbejdere role (X5): a small lookup that can grow. The migration seeds six rows; Key is the stable, unique
// identifier, Name the shown text (a rename is a data change, not a release).
public class WorkerRole : PnBase
{
    [Required]
    [StringLength(50)]
    public string Key { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int SortOrder { get; set; }

    public bool IsLeader { get; set; }
}
