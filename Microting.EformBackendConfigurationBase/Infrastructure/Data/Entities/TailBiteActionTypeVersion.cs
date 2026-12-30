// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

public class TailBiteActionTypeVersion : PnBase
{
    public int PropertyId { get; set; }
    [StringLength(50)] public string Code { get; set; }
    [StringLength(250)] public string Name { get; set; }
    public int SortOrder { get; set; }
    public int TailBiteActionTypeId { get; set; }
}
