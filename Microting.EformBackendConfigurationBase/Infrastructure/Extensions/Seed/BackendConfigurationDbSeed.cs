// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Extensions.Seed;

using Microsoft.EntityFrameworkCore;

public static class BackendConfigurationDbSeed
{
    public static ModelBuilder SeedLatest(this ModelBuilder modelBuilder)
    {
        return modelBuilder;
    }
}