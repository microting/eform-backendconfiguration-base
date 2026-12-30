// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class TailBiteRegistrationLocationVersion : PnBase
{
    public int RegistrationId { get; set; }
    public int PropertyLocationId { get; set; }
    public int MinorCount { get; set; }
    public int SevereCount { get; set; }
    public bool CountUnknown { get; set; }
    public TailBiteSeverity? LegacySeverity { get; set; }
    public int TailBiteRegistrationLocationId { get; set; }
}
