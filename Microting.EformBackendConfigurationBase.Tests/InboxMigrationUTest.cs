// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public class InboxMigrationUTest : DbTestFixture
{
    [Test]
    public async Task Migration_CreatesUniqueHubDocumentIdIndex()
    {
        var conn = DbContext.Database.GetDbConnection();
        await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText =
            "SELECT NON_UNIQUE FROM information_schema.STATISTICS " +
            "WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'InboxDocuments' " +
            "AND COLUMN_NAME = 'HubDocumentId'";
        var nonUnique = await cmd.ExecuteScalarAsync();

        Assert.That(nonUnique, Is.Not.Null, "index on InboxDocuments.HubDocumentId is missing");
        Assert.That(System.Convert.ToInt32(nonUnique), Is.EqualTo(0), "index must be unique");
    }

    [Test]
    public void Migration_IsApplied()
    {
        Assert.That(DbContext.Database.GetMigrations().Any(m => m.EndsWith("_AddInboundMailInbox")), Is.True);
    }
}
