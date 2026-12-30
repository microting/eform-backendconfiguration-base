// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;


public class ControlRolloutPropertyVersion : PnBase
{
    public int ControlRolloutPropertyId { get; set; }

    public int ControlRolloutId { get; set; }

    public int PropertyId { get; set; }

    public int? WorkerTagId { get; set; }

    public int? SeenRunNumber { get; set; }
}
