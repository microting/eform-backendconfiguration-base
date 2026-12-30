// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class TailBiteRuleVersion : PnBase
{
    public int PropertyLocationId { get; set; }
    public int? MinBittenPigs { get; set; }
    public int? MinSevere { get; set; }
    public int WindowDays { get; set; }
    public int CountDepth { get; set; }
    public int TailBiteRuleId { get; set; }
}
