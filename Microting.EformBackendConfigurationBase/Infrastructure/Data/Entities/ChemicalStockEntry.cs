// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

/// <summary>
/// One stock movement. Amount is the signed change of the placement's balance;
/// the balance is the sum of the placement's entries. Entries are never edited.
/// </summary>
public class ChemicalStockEntry : PnBase
{
    public int PlacementId { get; set; }

    [ForeignKey("PlacementId")]
    public virtual ChemicalPlacement Placement { get; set; }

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
