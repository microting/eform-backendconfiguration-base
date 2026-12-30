// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

public class PropertyTankVersion : PnBase
{
    public int PropertyTankId { get; set; }

    public int PropertyLocationId { get; set; }

    public bool IsOpen { get; set; }

    public bool HasAlarm { get; set; }

    public DateOnly? ChangedFrom { get; set; }

    [StringLength(500)]
    public string Note { get; set; }

    [StringLength(500)]
    public string ClosedReason { get; set; }
}
