// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Const;

// A module a new area of the type starts with; one row per type and module.
public class AreaTypeModule : PnBase
{
    public int AreaTypeId { get; set; }

    public LocationModule Module { get; set; }
}
