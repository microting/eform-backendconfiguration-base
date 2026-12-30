// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class PropertySelectedLanguageVersion : PnBase
{
    public int PropertySelectedLanguageId { get; set; }

    public int PropertyId { get; set; }

    public int LanguageId { get; set; }
}