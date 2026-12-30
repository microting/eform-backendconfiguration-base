// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class TailBiteOutbreakLinkVersion : PnBase
{
    public int OutbreakId { get; set; }
    public int RegistrationLocationId { get; set; }
    public int TailBiteOutbreakLinkId { get; set; }
}
