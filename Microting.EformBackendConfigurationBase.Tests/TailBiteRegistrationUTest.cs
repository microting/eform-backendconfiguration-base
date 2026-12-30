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
public class TailBiteRegistrationUTest : DbTestFixture
{
    [Test]
    public async Task ClientUuid_IsUnique()
    {
        var uuid = Guid.NewGuid();
        await NewRegistration(uuid).Create(DbContext);
        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewRegistration(uuid).Create(DbContext));
    }

    [Test]
    public async Task Row_StoresCountsAndLegacySeverity()
    {
        var reg = NewRegistration(Guid.NewGuid());
        await reg.Create(DbContext);
        await new TailBiteRegistrationLocation { RegistrationId = reg.Id, PropertyLocationId = (await NewPropertyLocation(DbContext)).Id, MinorCount = 0, SevereCount = 0, CountUnknown = true, LegacySeverity = TailBiteSeverity.Severe }.Create(DbContext);
        var row = await DbContext.TailBiteRegistrationLocations.SingleAsync();
        Assert.That(row.CountUnknown, Is.True);
        Assert.That(row.LegacySeverity, Is.EqualTo(TailBiteSeverity.Severe));
    }

    [Test]
    public async Task PhotoUuid_IsUnique()
    {
        var p = Guid.NewGuid();
        await new TailBiteRegistrationPhoto { PhotoUuid = p, PropertyId = 1, UploadedBySiteId = 7, RegistrationClientUuid = Guid.NewGuid(), SdkUploadedDataId = 1 }.Create(DbContext);
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await new TailBiteRegistrationPhoto { PhotoUuid = p, PropertyId = 1, UploadedBySiteId = 7, RegistrationClientUuid = Guid.NewGuid(), SdkUploadedDataId = 2 }.Create(DbContext));
    }

    [Test]
    public async Task SameLocationTwiceInOneRegistration_Rejected()
    {
        var reg = NewRegistration(Guid.NewGuid());
        await reg.Create(DbContext);
        var place = (await NewPropertyLocation(DbContext)).Id;
        await new TailBiteRegistrationLocation { RegistrationId = reg.Id, PropertyLocationId = place }.Create(DbContext);
        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await new TailBiteRegistrationLocation { RegistrationId = reg.Id, PropertyLocationId = place }.Create(DbContext));
    }
}
