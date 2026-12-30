// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Threading.Tasks;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public class TailBiteOccupancyUTest : DbTestFixture
{
    [Test]
    public async Task Occupancy_StoresSourceAsInt()
    {
        var occ = new TailBiteOccupancy { PropertyLocationId = (await TailBiteTestData.NewPropertyLocation(DbContext)).Id, PigCount = 360, Source = TailBiteOccupancySource.Manual, ValidFrom = new DateTime(2026, 9, 15, 0, 0, 0, DateTimeKind.Utc) };
        await occ.Create(DbContext);
        Assert.That((await DbContext.TailBiteOccupancies.AsNoTracking().SingleAsync()).Source, Is.EqualTo(TailBiteOccupancySource.Manual));
    }
}
