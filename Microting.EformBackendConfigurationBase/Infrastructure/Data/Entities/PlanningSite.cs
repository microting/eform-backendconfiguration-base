// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class PlanningSite: PnBase
{
    public int AreaRulePlanningsId { get; set; }

    public virtual AreaRulePlanning AreaRulePlanning { get; set; }

    public int SiteId { get; set; }

    public int? AreaRuleId { get; set; }

    public int? AreaId { get; set; }

    public int Status { get; set; } = 0;
}