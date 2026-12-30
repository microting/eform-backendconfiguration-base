// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Enum;

public class ChemicalStockEntryVersion : PnBase
{
    public int ChemicalStockEntryId { get; set; }
    public int PlacementId { get; set; }
    public ChemicalStockEntryKindEnum Kind { get; set; }
    public decimal? ContainerSize { get; set; }
    public ChemicalStockUnitEnum Unit { get; set; }
    public decimal Amount { get; set; }
    public int? ContainerCount { get; set; }

    [StringLength(100)]
    public string BatchLot { get; set; }

    public string Note { get; set; }
    public int ByUserId { get; set; }
    public DateTime At { get; set; }
}
