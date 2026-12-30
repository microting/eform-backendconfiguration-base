// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class AdhocRuleVersion : PnBase
{
    public int AdhocRuleId { get; set; }

    public string Key { get; set; }

    public bool Enabled { get; set; }

    public bool AppliesToAll { get; set; }
}
