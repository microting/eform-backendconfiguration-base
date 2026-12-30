// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

// One element of the Miljøtilsyn setup (E3) switched on for a property: a set row of the locked set on the
// Miljøtilsyn rollout, for the property itself (LocationKey 0, PropertyLocationId null) or for one stall section
// (LocationKey = PropertyLocationId). A live row means "on". ControlTemplateId null means "as for all"; NoTemplate
// means no control is made here. PropertyId and ControlTemplateId are loose keys. One row per (rollout, property,
// set row, place), removed rows included: a caller revives a removed row.
public class ControlSetupElement : PnBase
{
    public int ControlRolloutId { get; set; }

    public int PropertyId { get; set; }

    public int ControlSetTemplateId { get; set; }

    public int? PropertyLocationId { get; set; }

    public int LocationKey { get; set; }

    public int? ControlTemplateId { get; set; }

    public bool NoTemplate { get; set; }
}
