// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Factories;

using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class BackendConfigurationPnContextFactory : IDesignTimeDbContextFactory<BackendConfigurationPnDbContext>
{
    public BackendConfigurationPnDbContext CreateDbContext(string[] args)
    {
        var defaultCs = "Server = localhost; port = 3306; Database = backend-configuration-pn; user = root; password = secretpassword;Convert Zero Datetime = true;";
        var optionsBuilder = new DbContextOptionsBuilder<BackendConfigurationPnDbContext>();

        optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
            ServerVersion.AutoDetect(args.Any() ? args[0] : defaultCs)), mySqlOptionsAction: builder =>
        {
            builder.EnableRetryOnFailure();
        });
        //optionsBuilder.UseLazyLoadingProxies(true);

        return new BackendConfigurationPnDbContext(optionsBuilder.Options);
        // dotnet ef migrations add InitialCreate --project Microting.EformBackendConfigurationBase --startup-project DBMigrator
    }
}