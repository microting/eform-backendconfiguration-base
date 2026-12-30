// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Data.Common;
using Infrastructure.Data.Factories;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Connection strings for test databases of their own, derived from the design-time factory's
/// default (the CI MariaDB) with only the database name changed, so no credentials are repeated.
/// </summary>
internal static class TestDatabase
{
    internal static string AddressFor(string databaseName)
    {
        using var probe = new BackendConfigurationPnContextFactory().CreateDbContext(Array.Empty<string>());
        var current = probe.Database.GetConnectionString();
        var builder = new DbConnectionStringBuilder { ConnectionString = current };
        builder["Database"] = databaseName;
        return builder.ConnectionString;
    }
}
