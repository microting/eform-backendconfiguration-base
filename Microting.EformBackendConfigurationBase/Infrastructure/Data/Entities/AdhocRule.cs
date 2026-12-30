// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

// An Adhoc rule (spec §9), e.g. "submit_only". Key is unique.
public class AdhocRule : PnBase
{
    [StringLength(64)]
    public string Key { get; set; }

    public bool Enabled { get; set; }

    public bool AppliesToAll { get; set; }
}
