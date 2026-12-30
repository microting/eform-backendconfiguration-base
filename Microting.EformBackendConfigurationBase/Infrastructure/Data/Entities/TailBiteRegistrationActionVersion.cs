// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class TailBiteRegistrationActionVersion : PnBase
{
    public int RegistrationId { get; set; }
    public int ActionTypeId { get; set; }
    public int TailBiteRegistrationActionId { get; set; }
}
