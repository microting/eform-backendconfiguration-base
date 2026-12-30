// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class AreaRuleTranslationVersion: PnBase
{
    public int AreaRuleTranslationId { get; set; }

    public string Name { get; set; }

    public int LanguageId { get; set; }

    public int AreaRuleId { get; set; }
}