// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

public class TailBiteOccupancyVersion : PnBase
{
    public int PropertyLocationId { get; set; }
    public int PigCount { get; set; }
    public TailBiteOccupancySource Source { get; set; }
    public DateTime ValidFrom { get; set; }
    public int TailBiteOccupancyId { get; set; }
}
