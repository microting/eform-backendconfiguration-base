// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class SharedCalendarLinkVersion : PnBase
{
    public int SharedCalendarLinkId { get; set; }

    public int PropertyId { get; set; }

    [Required]
    [StringLength(64)]
    public string Code { get; set; }

    public int LanguageId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public int? RevokedByUserId { get; set; }
}
