// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Const;

// A place on a property (a stable, a room or an outdoor area), shared by the modules switched on in
// Modules. Self-FK without cascade: places are soft-deleted. PropertyId is a loose key.
public class PropertyLocation : PnBase
{
    public int PropertyId { get; set; }

    public int? ParentId { get; set; }

    public virtual PropertyLocation Parent { get; set; }

    public PropertyLocationKind Kind { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int SortOrder { get; set; }

    [StringLength(32)]
    public string QrCode { get; set; }

    // The area's optional type (AreaTypes); a foreign key to AreaType (Restrict) with no navigation.
    public int? AreaTypeId { get; set; }

    // Set when the area is closed (Afslut); null while it is open. Nothing reads it yet.
    public DateTime? ClosedAt { get; set; }

    public int? ClosedByUserId { get; set; }

    public virtual ICollection<PropertyLocationModule> Modules { get; set; } = new List<PropertyLocationModule>();
}
