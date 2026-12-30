// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// The tenant's inbound mail address. One row is Active; a rotated-out row keeps
/// working until GraceUntil. The hub only ever sees TokenHash.
/// </summary>
public class InboxAddress : PnBase
{
    [Required]
    [StringLength(254)]
    public string Address { get; set; }

    /// <summary>Lower-case hex SHA-256 of the token part of the local part.</summary>
    [Required]
    [StringLength(64)]
    public string TokenHash { get; set; }

    public bool Active { get; set; }

    public DateTime? GraceUntil { get; set; }
}
