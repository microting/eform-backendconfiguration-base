// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations.Schema;

public class AdhocArea : PnBase
{
    public int PropertyId { get; set; }

    [ForeignKey("PropertyId")]
    public virtual Property Property { get; set; }

    public string Name { get; set; }
}
