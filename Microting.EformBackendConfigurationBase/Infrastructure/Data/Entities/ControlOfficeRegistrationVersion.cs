// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

public class ControlOfficeRegistrationVersion : PnBase
{
    public int ControlOfficeRegistrationId { get; set; }

    public int MicrotingSdkCaseId { get; set; }

    public int RegisteredByUserId { get; set; }

    [Required]
    [StringLength(250)]
    public string RegisteredByName { get; set; }

    public DateTime RegisteredAt { get; set; }

    [StringLength(1000)]
    public string Note { get; set; }
}
