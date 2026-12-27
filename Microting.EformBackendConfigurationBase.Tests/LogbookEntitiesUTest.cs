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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WorkflowStates = eForm.Infrastructure.Constants.Constants.WorkflowStates;
using Infrastructure.Const;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literal table names.
#pragma warning disable EF1002, EF1003

// AddLogbooks (Compliance (ny) L2): the logbook placements and entries, each with a version table, and the logbook
// link on a rule hit.
[TestFixture]
public class LogbookEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "LogbookPlacements", "LogbookPlacementVersions", "LogbookEntries", "LogbookEntryVersions",
        "ControlRuleHits", "ControlRuleHitVersions"
    };

    protected override void DoSetup()
    {
        DbContext.Database.ExecuteSqlRaw(string.Concat(Tables.Select(t => "TRUNCATE `" + t + "`;")));
    }

    [Test]
    public void Enums_PersistedValuesNeverShift()
    {
        Assert.Multiple(() =>
        {
            Assert.That((int)LogbookEntryState.Open, Is.EqualTo(1));
            Assert.That((int)LogbookEntryState.Submitted, Is.EqualTo(2));
            Assert.That((int)FieldRuleCondition.LessThan, Is.EqualTo(6));
            Assert.That((int)FieldRuleCondition.LessOrEqual, Is.EqualTo(7));
            Assert.That((int)FieldRuleCondition.GreaterThan, Is.EqualTo(8));
            Assert.That((int)FieldRuleCondition.GreaterOrEqual, Is.EqualTo(9));
        });
    }

    [TestCase("LogbookPlacement")]
    [TestCase("LogbookEntry")]
    [TestCase("ControlRuleHit")]
    public async Task Create_ThenUpdate_CopiesEveryColumnToVersion(string entityName)
    {
        var entity = await CreateFilled(entityName);
        AssertLatestVersionMatches(entity, expectedVersions: 1);

        Change(entity);
        await entity.Update(DbContext);
        AssertLatestVersionMatches(entity, expectedVersions: 2);
    }

    [Test]
    public async Task EntryState_ReachesTheVersionRow()
    {
        var entry = NewEntry("entry-state");
        await entry.Create(DbContext);
        entry.State = LogbookEntryState.Submitted;
        await entry.Update(DbContext);

        var states = await DbContext.LogbookEntryVersions.AsNoTracking()
            .Where(v => v.LogbookEntryId == entry.Id).OrderBy(v => v.Version).Select(v => v.State).ToListAsync();
        Assert.That(states, Is.EqualTo(new[] { LogbookEntryState.Open, LogbookEntryState.Submitted }));
    }

    [Test]
    public async Task SecondPlacementSameTemplateAndProperty_IsRefused()
    {
        await NewPlacement(templateId: 3, propertyId: 4).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewPlacement(templateId: 3, propertyId: 4).Create(DbContext));
    }

    [Test]
    public async Task RemovedPlacement_StillHoldsTheKey_AndIsRevived()
    {
        var placement = NewPlacement(templateId: 3, propertyId: 4);
        await placement.Create(DbContext);
        await placement.Delete(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewPlacement(templateId: 3, propertyId: 4).Create(DbContext));
        DbContext.ChangeTracker.Clear();

        var removed = await DbContext.LogbookPlacements.SingleAsync();
        Assert.That(removed.WorkflowState, Is.EqualTo(WorkflowStates.Removed));
        removed.WorkflowState = WorkflowStates.Created;
        await removed.Update(DbContext);

        var revived = await DbContext.LogbookPlacements.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(revived.Id, Is.EqualTo(placement.Id));
            Assert.That(revived.WorkflowState, Is.EqualTo(WorkflowStates.Created));
            Assert.That(revived.Version, Is.EqualTo(3));
            Assert.That(DbContext.LogbookPlacementVersions.Count(v => v.LogbookPlacementId == placement.Id),
                Is.EqualTo(3));
        });
    }

    [Test]
    public async Task OtherTemplateOrProperty_IsAllowed()
    {
        await NewPlacement(templateId: 3, propertyId: 4).Create(DbContext);
        await NewPlacement(templateId: 3, propertyId: 5).Create(DbContext);
        await NewPlacement(templateId: 6, propertyId: 4).Create(DbContext);

        Assert.That(await DbContext.LogbookPlacements.CountAsync(), Is.EqualTo(3));
    }

    [Test]
    public async Task SecondEntrySameClientKey_IsRefused()
    {
        await NewEntry("2f9c4b1e-0d6a-4c1f-9a7e-1b2c3d4e5f60").Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewEntry("2f9c4b1e-0d6a-4c1f-9a7e-1b2c3d4e5f60").Create(DbContext));
    }

    [Test]
    public async Task EntryWithoutClientKey_IsRefused()
    {
        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewEntry(null).Create(DbContext));
    }

    private static LogbookPlacement NewPlacement(int templateId, int propertyId) => new()
    {
        ControlTemplateId = templateId,
        PropertyId = propertyId,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static LogbookEntry NewEntry(string clientKey) => new()
    {
        ClientKey = clientKey,
        ControlTemplateId = 3,
        LogbookPlacementId = 1,
        PropertyId = 4,
        SdkSiteId = 9,
        State = LogbookEntryState.Open,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    // Every column holds a value other than its default, so a column missing from the version table shows.
    private async Task<PnBase> CreateFilled(string entityName)
    {
        PnBase entity = entityName switch
        {
            "LogbookPlacement" => new LogbookPlacement
            {
                ControlTemplateId = 21, PropertyId = 11, CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "LogbookEntry" => new LogbookEntry
            {
                ClientKey = "6b1d7c2a-3e4f-4a5b-8c9d-0e1f2a3b4c5d", ControlTemplateId = 21, LogbookPlacementId = 22,
                PropertyId = 11, SdkSiteId = 31, MicrotingSdkCaseId = 41, CheckListId = 51,
                State = LogbookEntryState.Open, ClientCreatedAt = new DateTime(2027, 2, 1, 8, 15, 0),
                SubmittedAt = new DateTime(2027, 2, 1, 8, 20, 0), CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlRuleHit" => new ControlRuleHit
            {
                ControlTaskLinkId = 0, PropertyId = 11, ComplianceId = 0, LogbookEntryId = 81,
                MicrotingSdkCaseId = 41, FieldId = 51, FieldRuleId = 61, Action = FieldRuleAction.RequirePhoto,
                Source = ControlHitSource.App, EvidenceMissing = true, AdhocTaskId = 71, Text = "Mangler foto",
                CreatedByUserId = 5, UpdatedByUserId = 6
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
            case LogbookPlacement placement:
                placement.PropertyId = 12;
                break;
            case LogbookEntry entry:
                entry.State = LogbookEntryState.Submitted;
                entry.MicrotingSdkCaseId = 42;
                entry.SubmittedAt = new DateTime(2027, 2, 2, 9, 0, 0);
                break;
            case ControlRuleHit hit:
                hit.LogbookEntryId = 82;
                break;
        }
    }

    // As ControlStatusEntitiesUTest: every mapped scalar column of the stored entity row equals the same-named
    // column of its latest version row; the entity's Id is the version's <Entity>Id. Both rows are read back from
    // the database, so datetime(6) rounding applies to both sides alike.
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
        ((System.Collections.IEnumerable)typeof(LogbookEntitiesUTest)
            .GetMethod(nameof(RowsOf), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .MakeGenericMethod(type)
            .Invoke(this, new object[] { column, id })!).Cast<object>().ToList();

    private List<T> RowsOf<T>(string column, int id)
        where T : class =>
        DbContext.Set<T>().AsNoTracking().Where(v => EF.Property<int>(v, column) == id).ToList();
}

#pragma warning restore EF1002, EF1003
