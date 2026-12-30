// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;

public class InboxAddressVersion : PnBase
{
    public string Address { get; set; }

    public string TokenHash { get; set; }

    public bool Active { get; set; }

    public DateTime? GraceUntil { get; set; }

    [ForeignKey("InboxAddress")]
    public int InboxAddressId { get; set; }
}
