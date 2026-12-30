// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class AreaRuleTranslation : PnBase
{
    [StringLength(250)]
    public string Name { get; set; }

    public string Description { get; set; }

    public int LanguageId { get; set; }

    public int AreaRuleId { get; set; }

    [ForeignKey("AreaRuleId")]
    public virtual AreaRule AreaRule { get; set; }
}