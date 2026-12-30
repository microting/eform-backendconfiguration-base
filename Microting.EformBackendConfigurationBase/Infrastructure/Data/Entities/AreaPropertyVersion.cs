// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class AreaPropertyVersion : PnBase
{
    public int AreaPropertyId { get; set; }

    public int PropertyId { get; set; }
        
    public int AreaId { get; set; }
        
    public bool Checked { get; set; }

    public int GroupMicrotingUuid { get; set; }
}