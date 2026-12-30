// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Const;

// A customer's type of area (for example "Farestald"), with the modules a new area of that type starts with.
// NameKey is set by the caller; the model (BackendConfigurationPnDbContext) keeps it unique through LiveNameKey.
// ClosedAt/ClosedByUserId close a type without removing it.
public class AreaType : PnBase
{
    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    [Required]
    [StringLength(250)]
    public string NameKey { get; set; }

    public PropertyLocationKind Kind { get; set; }

    [StringLength(7)]
    public string Color { get; set; }

    public int SortOrder { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int? ClosedByUserId { get; set; }

    public virtual ICollection<AreaTypeModule> Modules { get; set; } = new List<AreaTypeModule>();
}
