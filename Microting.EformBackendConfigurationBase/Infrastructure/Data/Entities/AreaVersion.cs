// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Enum;

public class AreaVersion : PnBase
{
    public AreaTypesEnum Type { get; set; }

    public int ItemPlanningTagId { get; set; }

    public int AreaId { get; set; }

    public bool IsFarm { get; set; } = true;

    public bool IsDisabled { get; set; } = false;
}