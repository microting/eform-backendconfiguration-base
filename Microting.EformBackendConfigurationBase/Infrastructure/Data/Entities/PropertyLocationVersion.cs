// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Const;

public class PropertyLocationVersion : PnBase
{
    public int PropertyLocationId { get; set; }

    public int PropertyId { get; set; }

    public int? ParentId { get; set; }

    public PropertyLocationKind Kind { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int SortOrder { get; set; }

    [StringLength(32)]
    public string QrCode { get; set; }

    public int? AreaTypeId { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int? ClosedByUserId { get; set; }
}
