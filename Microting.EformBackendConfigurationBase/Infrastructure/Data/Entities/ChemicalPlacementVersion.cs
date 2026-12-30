// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using Enum;

public class ChemicalPlacementVersion : PnBase
{
    public int ChemicalPlacementId { get; set; }
    public int PropertyLocationId { get; set; }
    public int ChemicalId { get; set; }
    public int? ProductId { get; set; }
    public string PlacementNote { get; set; }
    public int RegisteredByUserId { get; set; }
    public DateTime RegisteredAt { get; set; }
    public int? RemovedByUserId { get; set; }
    public DateTime? RemovedAt { get; set; }
    public ChemicalRemovalReasonEnum? RemovalReason { get; set; }
    public string RemovalNote { get; set; }
    public int? MovedFromPlacementId { get; set; }
    public int? ObservedStatus { get; set; }
}
