// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class AdhocTaskTagVersion : PnBase
{
    public int AdhocTaskTagId { get; set; }

    public int AdhocTaskId { get; set; }

    public int AdhocTagId { get; set; }
}
