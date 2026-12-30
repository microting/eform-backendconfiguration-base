// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

// A slurry tank of the Miljøtilsyn setup (E3): the tank data of a shared outdoor area (PropertyLocation) with the
// Compliance module row. Its versions are the tank's history. ChangedFrom is "Gælder fra" of the last type change;
// ClosedReason is the reason given when the tank was closed (Nedlæg). One row per area, removed rows included.
public class PropertyTank : PnBase
{
    public int PropertyLocationId { get; set; }

    public bool IsOpen { get; set; }

    public bool HasAlarm { get; set; }

    public DateOnly? ChangedFrom { get; set; }

    [StringLength(500)]
    public string Note { get; set; }

    [StringLength(500)]
    public string ClosedReason { get; set; }
}
