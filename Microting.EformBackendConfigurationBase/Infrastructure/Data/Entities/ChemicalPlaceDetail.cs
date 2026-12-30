// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Kemi's own data for a Kemi place: a shared area (PropertyLocation) with a live Chemicals module row. The name,
/// parent and property are the area's. One row per area, removed rows included: a caller revives a removed row.
/// </summary>
public class ChemicalPlaceDetail : PnBase
{
    public int PropertyLocationId { get; set; }

    public string Description { get; set; }

    [StringLength(255)]
    public string PhotoFileName { get; set; }

    public int SortOrder { get; set; }
}
