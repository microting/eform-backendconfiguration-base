// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

// PnBase.MapVersion copies LogbookPlacement into this type by property name; the names must match.
public class LogbookPlacementVersion : PnBase
{
    public int LogbookPlacementId { get; set; }

    public int ControlTemplateId { get; set; }

    public int PropertyId { get; set; }
}
