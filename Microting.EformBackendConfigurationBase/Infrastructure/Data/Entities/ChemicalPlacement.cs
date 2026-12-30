// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using Enum;

/// <summary>
/// A register product kept at a Kemi place: a shared area (PropertyLocation) that Kemi uses. Open while RemovedAt
/// is null.
/// ChemicalId/ProductId reference the customer's chemical-base copy (no FK across databases).
/// </summary>
public class ChemicalPlacement : PnBase
{
    public int PropertyLocationId { get; set; }

    public int ChemicalId { get; set; }

    public int? ProductId { get; set; }

    public string PlacementNote { get; set; }

    /// <summary>eForm user id of the person who registered it.</summary>
    public int RegisteredByUserId { get; set; }

    public DateTime RegisteredAt { get; set; }

    public int? RemovedByUserId { get; set; }

    public DateTime? RemovedAt { get; set; }

    public ChemicalRemovalReasonEnum? RemovalReason { get; set; }

    public string RemovalNote { get; set; }

    public int? MovedFromPlacementId { get; set; }

    /// <summary>BMD Chemical.Status seen at registration; the alert job updates it on change.</summary>
    public int? ObservedStatus { get; set; }
}
