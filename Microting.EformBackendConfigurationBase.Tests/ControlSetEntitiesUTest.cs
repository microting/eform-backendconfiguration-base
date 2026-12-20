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
using Infrastructure.Const;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literal table names.
#pragma warning disable EF1002, EF1003

// AddControlSets, AddPropertyLocations, AddControlRollouts and AddControlOwnPoints: sets, places, rollouts,
// task links, drafts and own points, each with a version table.
[TestFixture]
public class ControlSetEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "ControlTemplates", "ControlTemplateVersions",
        "ControlSets", "ControlSetVersions", "ControlSetTemplates", "ControlSetTemplateVersions",
        "PropertyLocations", "PropertyLocationVersions", "PropertyLocationModules", "PropertyLocationModuleVersions",
        "ControlRollouts", "ControlRolloutVersions", "ControlRolloutProperties", "ControlRolloutPropertyVersions",
        "ControlRolloutRuns", "ControlRolloutRunVersions", "ControlTaskLinks", "ControlTaskLinkVersions",
        "ControlTemplateDrafts", "ControlTemplateDraftVersions", "ControlOwnPointForms", "ControlOwnPointFormVersions"
    };

    protected override void DoSetup()
    {
        DbContext.Database.ExecuteSqlRaw(
            "SET FOREIGN_KEY_CHECKS = 0;" + string.Concat(Tables.Select(t => "TRUNCATE `" + t + "`;")) +
            "SET FOREIGN_KEY_CHECKS = 1;");
    }

    [Test]
    public void Enums_PersistedValuesNeverShift()
    {
        Assert.Multiple(() =>
        {
            Assert.That((int)ControlAppliesTo.Property, Is.EqualTo(0));
            Assert.That((int)ControlAppliesTo.EachStable, Is.EqualTo(1));
            Assert.That((int)ControlAppliesTo.EachRoom, Is.EqualTo(2));
            Assert.That((int)ControlAppliesTo.EachOutdoor, Is.EqualTo(3));
            Assert.That((int)PropertyLocationKind.Stable, Is.EqualTo(1));
            Assert.That((int)PropertyLocationKind.Room, Is.EqualTo(2));
            Assert.That((int)PropertyLocationKind.Outdoor, Is.EqualTo(3));
            Assert.That((int)LocationModule.Compliance, Is.EqualTo(1));
            Assert.That((int)LocationModule.TailBite, Is.EqualTo(2));
            Assert.That((int)LocationModule.Chemicals, Is.EqualTo(3));
            Assert.That((int)LocationModule.Board, Is.EqualTo(4));
            Assert.That((int)ControlTaskPart.Main, Is.EqualTo(1));
            Assert.That((int)ControlTaskPart.OwnPoints, Is.EqualTo(2));
            Assert.That((int)ControlState.NotStarted, Is.EqualTo(1));
            Assert.That((int)ControlState.Running, Is.EqualTo(2));
            Assert.That((int)ControlState.Paused, Is.EqualTo(3));
            Assert.That((int)ControlState.Closed, Is.EqualTo(4));
            Assert.That((int)ControlChange.New, Is.EqualTo(1));
            Assert.That((int)ControlChange.Changed, Is.EqualTo(2));
            Assert.That((int)ControlChange.Unchanged, Is.EqualTo(3));
            Assert.That((int)ControlChange.LeftOut, Is.EqualTo(4));
        });
    }

    [TestCase("ControlSet")]
    [TestCase("ControlSetTemplate")]
    [TestCase("PropertyLocation")]
    [TestCase("PropertyLocationModule")]
    [TestCase("ControlRollout")]
    [TestCase("ControlRolloutProperty")]
    [TestCase("ControlRolloutRun")]
    [TestCase("ControlTaskLink")]
    [TestCase("ControlTemplateDraft")]
    [TestCase("ControlOwnPointForm")]
    public async Task Create_ThenUpdate_CopiesEveryColumnToVersion(string entityName)
    {
        var entity = await CreateFilled(entityName);
        AssertLatestVersionMatches(entity, expectedVersions: 1);

        Change(entity);
        await entity.Update(DbContext);
        AssertLatestVersionMatches(entity, expectedVersions: 2);

        if (entity is ControlTaskLink)
        {
            var version = await DbContext.ControlTaskLinkVersions.AsNoTracking()
                .OrderByDescending(v => v.Version).FirstAsync();
            Assert.That(version.State, Is.EqualTo(ControlState.Paused));
            Assert.That(version.LastChange, Is.EqualTo(ControlChange.LeftOut));
        }
    }

    [Test]
    public async Task SecondLinkWithSameKey_IsRefused()
    {
        var template = await NewTemplate();
        var set = await NewSet(null);
        var first = await NewRollout(set.Id);
        var second = await NewRollout(set.Id);
        await NewLink(first.Id, template.Id, 1).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewLink(second.Id, template.Id, 1).Create(DbContext));
    }

    [Test]
    public async Task SameKeyNextGeneration_IsAllowed()
    {
        var template = await NewTemplate();
        var set = await NewSet(null);
        var rollout = await NewRollout(set.Id);
        await NewLink(rollout.Id, template.Id, 1).Create(DbContext);
        await NewLink(rollout.Id, template.Id, 2).Create(DbContext);

        Assert.That(await DbContext.ControlTaskLinks.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task SecondSetSourceKey_IsRefused()
    {
        await NewSet("set.pig-farm");

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewSet("set.pig-farm"));
    }

    [Test]
    public async Task TwoNullSetSourceKeys_AreAllowed()
    {
        await NewSet(null);
        await NewSet(null);

        Assert.That(await DbContext.ControlSets.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task SecondSetTemplateWithSameAppliesTo_IsRefused()
    {
        var template = await NewTemplate();
        var set = await NewSet(null);
        await NewSetTemplate(set.Id, template.Id, ControlAppliesTo.EachStable).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewSetTemplate(set.Id, template.Id, ControlAppliesTo.EachStable).Create(DbContext));
    }

    [Test]
    public async Task SameTemplateOtherAppliesTo_IsAllowed()
    {
        var template = await NewTemplate();
        var set = await NewSet(null);
        await NewSetTemplate(set.Id, template.Id, ControlAppliesTo.EachStable).Create(DbContext);
        await NewSetTemplate(set.Id, template.Id, ControlAppliesTo.EachRoom).Create(DbContext);

        Assert.That(await DbContext.ControlSetTemplates.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task SecondModuleRowForPlace_IsRefused()
    {
        var place = await NewPlace();
        await NewModule(place.Id).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewModule(place.Id).Create(DbContext));
    }

    [Test]
    public async Task SecondRunNumber_IsRefused()
    {
        var set = await NewSet(null);
        var rollout = await NewRollout(set.Id);
        await NewRun(rollout.Id).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewRun(rollout.Id).Create(DbContext));
    }

    [Test]
    public async Task SecondDraftForTemplate_IsRefused()
    {
        var template = await NewTemplate();
        await NewDraft(template.Id).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewDraft(template.Id).Create(DbContext));
    }

    [Test]
    public async Task SecondOwnPointForm_IsRefused()
    {
        await NewOwnPointForm(30).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewOwnPointForm(31).Create(DbContext));
    }

    private async Task<ControlTemplate> NewTemplate()
    {
        var template = new ControlTemplate
        {
            CheckListId = 42, Type = ControlTemplateType.ScheduledControl, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await template.Create(DbContext);
        return template;
    }

    private async Task<ControlSet> NewSet(string sourceKey)
    {
        var set = new ControlSet { Name = "Svinebesætning", SourceKey = sourceKey, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await set.Create(DbContext);
        return set;
    }

    private async Task<ControlRollout> NewRollout(int setId)
    {
        var rollout = new ControlRollout
        {
            ControlSetId = setId, Name = "Udrulning", DefaultStartDate = new DateTime(2027, 1, 4),
            DefaultWorkerTagId = 3, StartHour = 7, Duration = 1, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await rollout.Create(DbContext);
        return rollout;
    }

    private async Task<PropertyLocation> NewPlace()
    {
        var place = new PropertyLocation
        {
            PropertyId = 1, Kind = PropertyLocationKind.Stable, Name = "Stald 1", CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await place.Create(DbContext);
        return place;
    }

    private static ControlSetTemplate NewSetTemplate(int setId, int templateId, ControlAppliesTo appliesTo) => new()
    {
        ControlSetId = setId,
        ControlTemplateId = templateId,
        AppliesTo = appliesTo,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static PropertyLocationModule NewModule(int placeId) => new()
    {
        PropertyLocationId = placeId,
        Module = LocationModule.Compliance,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlRolloutRun NewRun(int rolloutId) => new()
    {
        ControlRolloutId = rolloutId,
        RunNumber = 1,
        StartedAt = new DateTime(2027, 1, 4, 7, 0, 0),
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlTaskLink NewLink(int rolloutId, int templateId, int generation) => new()
    {
        ControlRolloutId = rolloutId,
        PropertyId = 1,
        ControlTemplateId = templateId,
        LocationKey = 0,
        Part = ControlTaskPart.Main,
        Generation = generation,
        State = ControlState.NotStarted,
        WrittenName = "Rengøring",
        LastChange = ControlChange.New,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlTemplateDraft NewDraft(int templateId) => new()
    {
        ControlTemplateId = templateId,
        ModelJson = "{}",
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlOwnPointForm NewOwnPointForm(int ownTemplateId) => new()
    {
        ControlTemplateId = ownTemplateId,
        ForControlTemplateId = 20,
        PropertyId = 1,
        LocationKey = 0,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    // Every column holds a value other than its default, so a column missing from the version table shows.
    private async Task<PnBase> CreateFilled(string entityName)
    {
        var template = await NewTemplate();
        var set = await NewSet(null);
        var rollout = await NewRollout(set.Id);
        var place = await NewPlace();

        PnBase entity = entityName switch
        {
            "ControlSet" => new ControlSet
            {
                Name = "Svinebesætning", Description = "Kontroller for svin", IsLocked = true,
                SourceKey = "microting.pig-farm", SourceVersion = 3, SourceSetId = 9,
                PublishClaimedAt = new DateTime(2026, 12, 17, 8, 30, 0), CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlSetTemplate" => new ControlSetTemplate
            {
                ControlSetId = set.Id, ControlTemplateId = template.Id, SortOrder = 4,
                AppliesTo = ControlAppliesTo.EachRoom, FallbackRepeatType = 2, FallbackRepeatEvery = 3,
                CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "PropertyLocation" => new PropertyLocation
            {
                PropertyId = 11, ParentId = place.Id, Kind = PropertyLocationKind.Room, Name = "Rum 2",
                SortOrder = 7, QrCode = "QR-0002", CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "PropertyLocationModule" => new PropertyLocationModule
            {
                PropertyLocationId = place.Id, Module = LocationModule.TailBite, CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlRollout" => new ControlRollout
            {
                ControlSetId = set.Id, Name = "Forår", DefaultStartDate = new DateTime(2027, 3, 1),
                DefaultWorkerTagId = 13, StartHour = 6.5, Duration = 1.5, LastRunId = 21,
                CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlRolloutProperty" => new ControlRolloutProperty
            {
                ControlRolloutId = rollout.Id, PropertyId = 11, WorkerTagId = 14, CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlRolloutRun" => new ControlRolloutRun
            {
                ControlRolloutId = rollout.Id, RunNumber = 2, StartedAt = new DateTime(2027, 3, 1, 6, 0, 0),
                FinishedAt = new DateTime(2027, 3, 1, 6, 2, 0), New = 1, Changed = 2, Unchanged = 3, LeftOut = 4,
                Failed = 5, ErrorText = "Ingen gruppe", CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlTaskLink" => new ControlTaskLink
            {
                ControlRolloutId = rollout.Id, PropertyId = 11, ControlTemplateId = template.Id,
                PropertyLocationId = place.Id, LocationKey = place.Id, Part = ControlTaskPart.OwnPoints,
                Generation = 2, AreaRulePlanningId = 31, ItemPlanningId = 32, State = ControlState.Running,
                ClosedAt = new DateTime(2027, 4, 1, 9, 0, 0), WrittenCheckListId = 33, WrittenName = "Rengøring",
                WrittenRepeatType = 3, WrittenRepeatEvery = 6, WrittenWorkerTagId = 13, LastRunId = 21,
                LastChange = ControlChange.Changed, PendingChange = "{\"repeatEvery\":3}",
                CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlTemplateDraft" => new ControlTemplateDraft
            {
                ControlTemplateId = template.Id, ModelJson = "{\"name\":\"Rengøring\"}", CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlOwnPointForm" => new ControlOwnPointForm
            {
                ControlTemplateId = 40, ForControlTemplateId = template.Id, PropertyId = 11, LocationKey = place.Id,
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
            case ControlSet set:
                set.Name = "Svinebesætning 2";
                set.SourceVersion = 4;
                break;
            case ControlSetTemplate setTemplate:
                setTemplate.SortOrder = 5;
                setTemplate.FallbackRepeatEvery = 6;
                break;
            case PropertyLocation place:
                place.Name = "Rum 3";
                place.SortOrder = 8;
                break;
            case PropertyLocationModule module:
                module.Module = LocationModule.Chemicals;
                break;
            case ControlRollout rollout:
                rollout.Name = "Efterår";
                rollout.StartHour = 8;
                break;
            case ControlRolloutProperty rolloutProperty:
                rolloutProperty.WorkerTagId = 15;
                break;
            case ControlRolloutRun run:
                run.Failed = 6;
                run.ErrorText = "Ingen medlemmer";
                break;
            case ControlTaskLink link:
                link.State = ControlState.Paused;
                link.LastChange = ControlChange.LeftOut;
                break;
            case ControlTemplateDraft draft:
                draft.ModelJson = "{\"name\":\"Rengøring 2\"}";
                break;
            case ControlOwnPointForm form:
                form.ControlTemplateId = 41;
                break;
        }
    }

    // Reflection over the model: every mapped scalar column of the stored entity row equals the same-named
    // column of its latest version row; the entity's Id is the version's <Entity>Id. Both rows are read back
    // from the database, so datetime(6) rounding applies to both sides alike.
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
        ((System.Collections.IEnumerable)typeof(ControlSetEntitiesUTest)
            .GetMethod(nameof(RowsOf), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .MakeGenericMethod(type)
            .Invoke(this, new object[] { column, id })!).Cast<object>().ToList();

    private List<T> RowsOf<T>(string column, int id)
        where T : class =>
        DbContext.Set<T>().AsNoTracking().Where(v => EF.Property<int>(v, column) == id).ToList();
}

#pragma warning restore EF1002, EF1003
