// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

// The office's registration of one round, keyed by the SDK case (the only lookup key: Update soft-deletes the
// Compliance row). The worker and the done date are on the SDK case; RegisteredByName is kept because users can be
// deleted and the name must still show.
public class ControlOfficeRegistration : PnBase
{
    public int MicrotingSdkCaseId { get; set; }

    public int RegisteredByUserId { get; set; }

    [Required]
    [StringLength(250)]
    public string RegisteredByName { get; set; }

    public DateTime RegisteredAt { get; set; }

    [StringLength(1000)]
    public string Note { get; set; }
}
