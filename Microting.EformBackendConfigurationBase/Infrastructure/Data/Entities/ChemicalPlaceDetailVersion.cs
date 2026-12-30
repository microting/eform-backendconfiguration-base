// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

// PnBase.MapVersion copies ChemicalPlaceDetail into this type by property name; the names must match.
public class ChemicalPlaceDetailVersion : PnBase
{
    public int ChemicalPlaceDetailId { get; set; }

    public int PropertyLocationId { get; set; }

    public string Description { get; set; }

    [StringLength(255)]
    public string PhotoFileName { get; set; }

    public int SortOrder { get; set; }
}
