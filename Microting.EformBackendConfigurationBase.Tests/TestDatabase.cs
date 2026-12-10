/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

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
