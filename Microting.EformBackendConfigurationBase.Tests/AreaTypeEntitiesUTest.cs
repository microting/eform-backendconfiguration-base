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
using System.Linq;
using System.Threading.Tasks;
using Infrastructure.Const;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literal table names.
#pragma warning disable EF1002, EF1003

// AreaTypes: the customer's types of areas, their default modules and the optional type on a shared area, each with
// a version table.
[TestFixture]
public class AreaTypeEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test. DELETE, not
    // TRUNCATE, because AreaTypes is referenced by foreign keys.
    protected override void DoSetup()
    {
        DbContext.Database.ExecuteSqlRaw(
            "UPDATE `PropertyLocations` SET `AreaTypeId` = NULL;" +
            "DELETE FROM `AreaTypeModules`;DELETE FROM `AreaTypeModuleVersions`;" +
            "DELETE FROM `AreaTypes`;DELETE FROM `AreaTypeVersions`;");
    }

    [Test]
    public async Task AreaType_CreateUpdateDelete_WritesVersions()
    {
        var type = NewType("Farestald");
        type.Color = "#d04d4d";
        await type.Create(DbContext);

        type.Name = "Farestald 2";
        type.NameKey = "farestald2";
        type.ClosedAt = new DateTime(2027, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        type.ClosedByUserId = 7;
        await type.Update(DbContext);

        await type.Delete(DbContext);

        var versions = await DbContext.AreaTypeVersions.AsNoTracking()
            .Where(v => v.AreaTypeId == type.Id).OrderBy(v => v.Version).ToListAsync();
        Assert.That(versions.Select(v => v.Version), Is.EqualTo(new[] { 1, 2, 3 }));
        Assert.Multiple(() =>
        {
            Assert.That(versions[0].Name, Is.EqualTo("Farestald"));
            Assert.That(versions[0].NameKey, Is.EqualTo("farestald"));
            Assert.That(versions[0].Kind, Is.EqualTo(PropertyLocationKind.Stable));
            Assert.That(versions[0].Color, Is.EqualTo("#d04d4d"));
            Assert.That(versions[0].ClosedAt, Is.Null);
            Assert.That(versions[0].ClosedByUserId, Is.Null);
            Assert.That(versions[1].Name, Is.EqualTo("Farestald 2"));
            Assert.That(versions[1].NameKey, Is.EqualTo("farestald2"));
            Assert.That(versions[1].ClosedAt, Is.Not.Null);
            Assert.That(versions[1].ClosedByUserId, Is.EqualTo(7));
            Assert.That(versions[2].WorkflowState, Is.EqualTo("removed"));
        });
    }

    [Test]
    public async Task AreaTypeModule_UniquePair_RefusesSecondRow()
    {
        var type = NewType("Farestald");
        await type.Create(DbContext);
        await NewModule(type.Id, LocationModule.Compliance).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewModule(type.Id, LocationModule.Compliance).Create(DbContext));
        DbContext.ChangeTracker.Clear();

        await NewModule(type.Id, LocationModule.TailBite).Create(DbContext);
        var module = await DbContext.AreaTypeModules.AsNoTracking().FirstAsync(m => m.Module == LocationModule.TailBite);
        var version = await DbContext.AreaTypeModuleVersions.AsNoTracking()
            .SingleAsync(v => v.AreaTypeModuleId == module.Id);
        Assert.That(version.AreaTypeId, Is.EqualTo(type.Id));
    }

    [Test]
    public async Task PropertyLocation_AreaTypeId_WrittenToItsVersion()
    {
        var type = NewType("Farestald");
        await type.Create(DbContext);
        var place = new PropertyLocation
        {
            PropertyId = 1, Kind = PropertyLocationKind.Stable, Name = "Stald 1", CreatedByUserId = 1,
            UpdatedByUserId = 1
        };
        await place.Create(DbContext);

        place.AreaTypeId = type.Id;
        await place.Update(DbContext);

        var versions = await DbContext.PropertyLocationVersions.AsNoTracking()
            .Where(v => v.PropertyLocationId == place.Id).OrderBy(v => v.Version).ToListAsync();
        Assert.That(versions.Select(v => v.AreaTypeId), Is.EqualTo(new int?[] { null, type.Id }));
    }

    [Test]
    public async Task LiveNameKey_ClosedKeepsTheKey_RemovedFreesIt()
    {
        var first = NewType("Farestald");
        await first.Create(DbContext);
        first.ClosedAt = DateTime.UtcNow;
        first.ClosedByUserId = 1;
        await first.Update(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewType("Farestald").Create(DbContext),
            "a closed type keeps its key");
        DbContext.ChangeTracker.Clear();

        var closed = await DbContext.AreaTypes.SingleAsync(t => t.Id == first.Id);
        await closed.Delete(DbContext);

        var second = NewType("Farestald");
        await second.Create(DbContext);
        Assert.That(second.Id, Is.GreaterThan(0));
    }

    private static AreaType NewType(string name) => new()
    {
        Name = name,
        NameKey = name.ToLowerInvariant().Replace(" ", string.Empty),
        Kind = PropertyLocationKind.Stable,
        SortOrder = 1,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static AreaTypeModule NewModule(int typeId, LocationModule module) => new()
    {
        AreaTypeId = typeId, Module = module, CreatedByUserId = 1, UpdatedByUserId = 1
    };
}

#pragma warning restore EF1002, EF1003
