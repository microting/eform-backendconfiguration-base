// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;
using Enum;

public class Area : PnBase
{
    public AreaTypesEnum Type { get; set; }

    public int ItemPlanningTagId { get; set; }

    public virtual List<AreaRule> AreaRules { get; set; }
        = new();

    public virtual List<AreaTranslation> AreaTranslations { get; set; }
        = new();

    public virtual AreaInitialField AreaInitialField { get; set; }
        = new();

    public virtual List<AreaProperty> AreaProperties { get; set; }
        = new();

    public bool IsFarm { get; set; } = true;

    public bool IsDisabled { get; set; } = false;
}