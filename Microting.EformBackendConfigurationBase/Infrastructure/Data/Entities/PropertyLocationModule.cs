// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Const;

// A module that uses a place; one row per place and module.
public class PropertyLocationModule : PnBase
{
    public int PropertyLocationId { get; set; }

    public LocationModule Module { get; set; }
}
