// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

public class TailBiteOutbreakVersion : PnBase
{
    public int PropertyId { get; set; }
    public int PropertyLocationId { get; set; }
    public int RuleId { get; set; }
    public int RuleVersion { get; set; }
    public DateTime OpenedAt { get; set; }
    public int OpenedByRegistrationId { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int? ClosedBySiteId { get; set; }
    public int TailBiteOutbreakId { get; set; }
}
