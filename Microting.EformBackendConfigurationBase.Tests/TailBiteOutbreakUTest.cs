// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Threading.Tasks;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using static TailBiteTestData;

[TestFixture]
public class TailBiteOutbreakUTest : DbTestFixture
{
    [Test]
    public async Task TwoOpenOutbreaks_SameLocation_Rejected()
    {
        var place = (await NewPropertyLocation(DbContext)).Id;
        await Open(place).Create(DbContext);
        await Assert.ThrowsAsync<DbUpdateException>(async () => await Open(place).Create(DbContext));
    }

    [Test]
    public async Task ClosedThenNewOpen_SameLocation_Allowed()
    {
        var place = (await NewPropertyLocation(DbContext)).Id;
        var first = Open(place);
        await first.Create(DbContext);
        first.ClosedAt = new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc);
        first.ClosedBySiteId = 7;
        await first.Update(DbContext);
        await Open(place).Create(DbContext);
        Assert.That(await DbContext.TailBiteOutbreaks.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task RemovedOpenOutbreak_DoesNotBlockNewOne()
    {
        var place = (await NewPropertyLocation(DbContext)).Id;
        var first = Open(place);
        await first.Create(DbContext);
        await first.Delete(DbContext);
        await Open(place).Create(DbContext);
        Assert.That(await DbContext.TailBiteOutbreaks.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task VersionTable_HasNoOpenKeyColumn()
    {
        var conn = DbContext.Database.GetDbConnection();
        await conn.OpenAsync();
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'TailBiteOutbreakVersions' AND COLUMN_NAME = 'OpenKey'";
        Assert.That(Convert.ToInt32(await cmd.ExecuteScalarAsync()), Is.EqualTo(0));
    }

    [Test]
    public async Task Link_ToMissingOutbreak_Rejected()
    {
        var reg = NewRegistration(Guid.NewGuid(), new DateTime(2026, 10, 1, 6, 0, 0, DateTimeKind.Utc));
        await reg.Create(DbContext);
        var regLoc = new TailBiteRegistrationLocation { RegistrationId = reg.Id, PropertyLocationId = (await NewPropertyLocation(DbContext)).Id };
        await regLoc.Create(DbContext);
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await new TailBiteOutbreakLink { OutbreakId = 999999, RegistrationLocationId = regLoc.Id }.Create(DbContext));
    }
}
