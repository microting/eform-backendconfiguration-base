// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class AdhocTag : PnBase
{
    public string Name { get; set; }

    // null = global tag; non-null = SDK site id of the owning worker (a user-created tag)
    public int? OwnerWorkerId { get; set; }
}
