// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class ControlSetupElementVersion : PnBase
{
    public int ControlSetupElementId { get; set; }

    public int ControlRolloutId { get; set; }

    public int PropertyId { get; set; }

    public int ControlSetTemplateId { get; set; }

    public int? PropertyLocationId { get; set; }

    public int LocationKey { get; set; }

    public int? ControlTemplateId { get; set; }

    public bool NoTemplate { get; set; }
}
