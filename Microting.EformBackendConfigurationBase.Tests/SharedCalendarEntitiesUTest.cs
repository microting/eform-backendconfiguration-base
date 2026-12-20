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
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literal table names.
#pragma warning disable EF1002, EF1003

// AddSharedCalendarLinks and AddSharedCalendarSets: the show-only calendar's links and the control sets chosen per
// property, each with a version table.
[TestFixture]
public class SharedCalendarEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "SharedCalendarLinks", "SharedCalendarLinkVersions", "SharedCalendarSets", "SharedCalendarSetVersions"
    };

    protected override void DoSetup()
    {
        DbContext.Database.ExecuteSqlRaw(string.Concat(Tables.Select(t => "TRUNCATE `" + t + "`;")));
    }

    [TestCase("SharedCalendarLink")]
    [TestCase("SharedCalendarSet")]
    public async Task Create_ThenUpdate_CopiesEveryColumnToVersion(string entityName)
    {
        var entity = await CreateFilled(entityName);
        AssertLatestVersionMatches(entity, expectedVersions: 1);

        Change(entity);
        await entity.Update(DbContext);
        AssertLatestVersionMatches(entity, expectedVersions: 2);
    }

    [Test]
    public async Task Link_Update_CopiesExpiryAndRevocationToVersion()
    {
        var link = await CreateFilled("SharedCalendarLink");
        Change(link);
        await link.Update(DbContext);

        var version = await DbContext.SharedCalendarLinkVersions.AsNoTracking()
            .OrderByDescending(v => v.Version).FirstAsync();
        Assert.Multiple(() =>
        {
            Assert.That(version.ExpiresAt, Is.EqualTo(new DateTime(2027, 6, 30)));
            Assert.That(version.RevokedAt, Is.EqualTo(new DateTime(2027, 3, 1, 10, 15, 0)));
            Assert.That(version.RevokedByUserId, Is.EqualTo(9));
        });
    }

    [Test]
    public async Task SecondSetRowSamePropertyAndSet_IsRefused()
    {
        await NewSet(propertyId: 11, controlSetId: 3).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewSet(propertyId: 11, controlSetId: 3).Create(DbContext));
    }

    [Test]
    public async Task OtherPropertyOrSet_IsAllowed()
    {
        await NewSet(propertyId: 11, controlSetId: 3).Create(DbContext);
        await NewSet(propertyId: 11, controlSetId: 4).Create(DbContext);
        await NewSet(propertyId: 12, controlSetId: 3).Create(DbContext);

        Assert.That(await DbContext.SharedCalendarSets.CountAsync(), Is.EqualTo(3));
    }

    [Test]
    public async Task SecondLinkSameCode_IsRefused()
    {
        await NewLink(propertyId: 11, code: "abc").Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewLink(propertyId: 12, code: "abc").Create(DbContext));
    }

    [Test]
    public async Task SecondLinkSameProperty_IsAllowed()
    {
        // One live link per property is the service's rule (under the property lock), not the schema's:
        // withdrawn links stay as rows.
        await NewLink(propertyId: 11, code: "abc").Create(DbContext);
        await NewLink(propertyId: 11, code: "def").Create(DbContext);

        Assert.That(await DbContext.SharedCalendarLinks.CountAsync(), Is.EqualTo(2));
    }

    private static SharedCalendarSet NewSet(int propertyId, int controlSetId) => new()
    {
        PropertyId = propertyId,
        ControlSetId = controlSetId,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static SharedCalendarLink NewLink(int propertyId, string code) => new()
    {
        PropertyId = propertyId,
        Code = code,
        LanguageId = 1,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    // Every column holds a value other than its default, so a column missing from the version table shows.
    private async Task<PnBase> CreateFilled(string entityName)
    {
        PnBase entity = entityName switch
        {
            "SharedCalendarLink" => new SharedCalendarLink
            {
                PropertyId = 11, Code = new string('k', 64), LanguageId = 2, ExpiresAt = new DateTime(2027, 5, 31),
                CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "SharedCalendarSet" => new SharedCalendarSet
            {
                PropertyId = 12, ControlSetId = 21, CreatedByUserId = 5, UpdatedByUserId = 6
            },
            _ => throw new ArgumentOutOfRangeException(nameof(entityName))
        };
        await entity.Create(DbContext);

        return entity;
    }

    private static void Change(PnBase entity)
    {
        entity.UpdatedByUserId = 8;
        switch (entity)
        {
            case SharedCalendarLink link:
                link.ExpiresAt = new DateTime(2027, 6, 30);
                link.RevokedAt = new DateTime(2027, 3, 1, 10, 15, 0);
                link.RevokedByUserId = 9;
                break;
            case SharedCalendarSet set:
                set.WorkflowState = "removed";
                break;
        }
    }

    // Reflection over the model, as ControlStatusEntitiesUTest: every mapped scalar column of the stored entity row
    // equals the same-named column of its latest version row; the entity's Id is the version's <Entity>Id. Both
    // rows are read back from the database, so datetime(6) and date rounding apply to both sides alike.
    private void AssertLatestVersionMatches(PnBase entity, int expectedVersions)
    {
        var entityType = entity.GetType();
        var versionType = entityType.Assembly.GetType(entityType.FullName + "Version", throwOnError: true)!;
        var foreignKey = entityType.Name + "Id";
        var versionColumns = DbContext.Model.FindEntityType(versionType)!.GetProperties().Select(p => p.Name).ToList();

        var stored = Rows(entityType, "Id", entity.Id).Single();
        var versions = Rows(versionType, foreignKey, entity.Id);
        Assert.That(versions, Has.Count.EqualTo(expectedVersions));
        var latest = versions.OrderBy(r => ((PnBase)r).Version).Last();

        Assert.Multiple(() =>
        {
            foreach (var property in DbContext.Model.FindEntityType(entityType)!.GetProperties())
            {
                var target = property.Name == "Id" ? foreignKey : property.Name;
                Assert.That(versionColumns, Does.Contain(target), entityType.Name + "Version lacks " + target);
                if (versionColumns.Contains(target))
                {
                    Assert.That(versionType.GetProperty(target)!.GetValue(latest),
                        Is.EqualTo(property.PropertyInfo!.GetValue(stored)), entityType.Name + "." + property.Name);
                }
            }
        });
    }

    private List<object> Rows(Type type, string column, int id) =>
        ((IEnumerable)typeof(SharedCalendarEntitiesUTest)
            .GetMethod(nameof(RowsOf), BindingFlags.NonPublic | BindingFlags.Instance)!
            .MakeGenericMethod(type)
            .Invoke(this, new object[] { column, id })!).Cast<object>().ToList();

    private List<T> RowsOf<T>(string column, int id)
        where T : class =>
        DbContext.Set<T>().AsNoTracking().Where(v => EF.Property<int>(v, column) == id).ToList();
}

#pragma warning restore EF1002, EF1003
