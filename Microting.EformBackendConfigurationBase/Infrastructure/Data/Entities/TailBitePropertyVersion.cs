// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

public class TailBitePropertyVersion : PnBase
{
    public int PropertyId { get; set; }
    public bool Enabled { get; set; }
    public DateTime? EnabledAt { get; set; }
    public int TailBitePropertyId { get; set; }
}
