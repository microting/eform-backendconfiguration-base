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
using WorkflowStates = eForm.Infrastructure.Constants.Constants.WorkflowStates;
using Infrastructure.Const;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literal table names.
#pragma warning disable EF1002, EF1003

// MiljoetilsynSetup (Compliance (ny) E3): the elements of the Miljøtilsyn setup per property, the slurry tanks, each
// with a version table, and the ControlAppliesTo values the locked Miljøtilsyn set uses.
[TestFixture]
public class MiljoetilsynSetupEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "ControlTemplates", "ControlTemplateVersions",
        "ControlSets", "ControlSetVersions", "ControlSetTemplates", "ControlSetTemplateVersions",
        "PropertyLocations", "PropertyLocationVersions", "ControlRollouts", "ControlRolloutVersions",
        "ControlSetupElements", "ControlSetupElementVersions", "PropertyTanks", "PropertyTankVersions"
    };

    protected override void DoSetup()
    {
        DbContext.Database.ExecuteSqlRaw(
            "SET FOREIGN_KEY_CHECKS = 0;" + string.Concat(Tables.Select(t => "TRUNCATE `" + t + "`;")) +
            "SET FOREIGN_KEY_CHECKS = 1;");
    }

    [Test]
    public void ControlAppliesTo_MiljoetilsynValuesFollowTheExistingOnes()
    {
        Assert.Multiple(() =>
        {
            Assert.That((int)ControlAppliesTo.EachOutdoor, Is.EqualTo(3));
            Assert.That((int)ControlAppliesTo.EachSelectedStable, Is.EqualTo(4));
            Assert.That((int)ControlAppliesTo.EachOpenTank, Is.EqualTo(5));
            Assert.That((int)ControlAppliesTo.EachOpenTankWithAlarm, Is.EqualTo(6));
            Assert.That((int)ControlAppliesTo.EachClosedTank, Is.EqualTo(7));
            Assert.That((int)ControlAppliesTo.EachClosedTankWithAlarm, Is.EqualTo(8));
        });
    }

    [Test]
    public async Task Element_Create_SavesAndWritesVersionRow()
    {
        var (rollout, setTemplate) = await NewRolloutAndSetRow();
        var stable = await NewPlace(PropertyLocationKind.Stable, "Klima 1");

        var element = NewElement(rollout.Id, setTemplate.Id, stable.Id);
        element.ControlTemplateId = 42;
        await element.Create(DbContext);

        var saved = await DbContext.ControlSetupElements.AsNoTracking().SingleAsync();
        var version = await DbContext.ControlSetupElementVersions.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(saved.PropertyLocationId, Is.EqualTo(stable.Id));
            Assert.That(saved.LocationKey, Is.EqualTo(stable.Id));
            Assert.That(saved.ControlTemplateId, Is.EqualTo(42));
            Assert.That(saved.NoTemplate, Is.False);
            Assert.That(saved.WorkflowState, Is.EqualTo(WorkflowStates.Created));
            Assert.That(version.ControlSetupElementId, Is.EqualTo(element.Id));
            Assert.That(version.ControlRolloutId, Is.EqualTo(rollout.Id));
            Assert.That(version.ControlSetTemplateId, Is.EqualTo(setTemplate.Id));
            Assert.That(version.PropertyLocationId, Is.EqualTo(stable.Id));
            Assert.That(version.ControlTemplateId, Is.EqualTo(42));
            Assert.That(version.Version, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task Element_SecondRowSameKey_IsRefused_EvenWhenTheFirstIsRemoved_AndTheRemovedOneIsRevived()
    {
        var (rollout, setTemplate) = await NewRolloutAndSetRow();
        var element = NewElement(rollout.Id, setTemplate.Id, null);
        await element.Create(DbContext);
        await element.Delete(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewElement(rollout.Id, setTemplate.Id, null).Create(DbContext));
        DbContext.ChangeTracker.Clear();

        var removed = await DbContext.ControlSetupElements.SingleAsync();
        removed.WorkflowState = WorkflowStates.Created;
        removed.NoTemplate = true;
        await removed.Update(DbContext);

        var versions = await DbContext.ControlSetupElementVersions.AsNoTracking()
            .Where(v => v.ControlSetupElementId == element.Id).OrderBy(v => v.Version).ToListAsync();
        Assert.Multiple(() =>
        {
            Assert.That(versions.Select(v => v.WorkflowState),
                Is.EqualTo(new[] { WorkflowStates.Created, WorkflowStates.Removed, WorkflowStates.Created }));
            Assert.That(versions.Last().NoTemplate, Is.True);
        });
    }

    [Test]
    public async Task Element_OtherPlaceOrPropertyOrSetRow_IsAllowed()
    {
        var (rollout, setTemplate) = await NewRolloutAndSetRow();
        var stable = await NewPlace(PropertyLocationKind.Stable, "Klima 1");

        await NewElement(rollout.Id, setTemplate.Id, null).Create(DbContext);
        await NewElement(rollout.Id, setTemplate.Id, stable.Id).Create(DbContext);
        var otherProperty = NewElement(rollout.Id, setTemplate.Id, null);
        otherProperty.PropertyId = 2;
        await otherProperty.Create(DbContext);

        Assert.That(await DbContext.ControlSetupElements.CountAsync(), Is.EqualTo(3));
    }

    [Test]
    public async Task Element_WithAnUnknownRollout_IsRefused()
    {
        var (_, setTemplate) = await NewRolloutAndSetRow();

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewElement(999, setTemplate.Id, null).Create(DbContext));
    }

    [Test]
    public async Task Tank_Create_AndTypeChange_KeepTheHistoryInVersions()
    {
        var place = await NewPlace(PropertyLocationKind.Outdoor, "Gyllebeholder 1");
        var tank = new PropertyTank
        {
            PropertyLocationId = place.Id, IsOpen = true, HasAlarm = false, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await tank.Create(DbContext);

        tank.IsOpen = false;
        tank.HasAlarm = true;
        tank.ChangedFrom = new DateOnly(2027, 1, 4);
        tank.Note = "Overdækket";
        await tank.Update(DbContext);
        tank.ClosedReason = "Revet ned";
        await tank.Update(DbContext);

        var versions = await DbContext.PropertyTankVersions.AsNoTracking()
            .Where(v => v.PropertyTankId == tank.Id).OrderBy(v => v.Version).ToListAsync();
        Assert.Multiple(() =>
        {
            Assert.That(versions.Select(v => v.IsOpen), Is.EqualTo(new[] { true, false, false }));
            Assert.That(versions.Select(v => v.HasAlarm), Is.EqualTo(new[] { false, true, true }));
            Assert.That(versions[1].ChangedFrom, Is.EqualTo(new DateOnly(2027, 1, 4)));
            Assert.That(versions[1].Note, Is.EqualTo("Overdækket"));
            Assert.That(versions[2].ClosedReason, Is.EqualTo("Revet ned"));
            Assert.That(versions.Select(v => v.PropertyLocationId), Is.All.EqualTo(place.Id));
        });
    }

    [Test]
    public async Task Tank_SecondRowForTheSameArea_IsRefused_EvenWhenTheFirstIsRemoved()
    {
        var place = await NewPlace(PropertyLocationKind.Outdoor, "Gyllebeholder 1");
        var tank = new PropertyTank
        {
            PropertyLocationId = place.Id, IsOpen = true, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await tank.Create(DbContext);
        await tank.Delete(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await new PropertyTank
            {
                PropertyLocationId = place.Id, CreatedByUserId = 1, UpdatedByUserId = 1
            }.Create(DbContext));
    }

    private async Task<(ControlRollout Rollout, ControlSetTemplate SetTemplate)> NewRolloutAndSetRow()
    {
        var template = new ControlTemplate
        {
            CheckListId = 7, Type = ControlTemplateType.ScheduledControl, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await template.Create(DbContext);
        var set = new ControlSet
        {
            Name = "Miljøtilsyn", SourceKey = "miljoetilsyn", IsLocked = true, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await set.Create(DbContext);
        var setTemplate = new ControlSetTemplate
        {
            ControlSetId = set.Id, ControlTemplateId = template.Id, AppliesTo = ControlAppliesTo.EachSelectedStable,
            CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await setTemplate.Create(DbContext);
        var rollout = new ControlRollout
        {
            ControlSetId = set.Id, Name = "Miljøtilsyn", DefaultStartDate = new DateTime(2027, 1, 4),
            DefaultWorkerTagId = 0, StartHour = 7, Duration = 1, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await rollout.Create(DbContext);
        return (rollout, setTemplate);
    }

    private async Task<PropertyLocation> NewPlace(PropertyLocationKind kind, string name)
    {
        var place = new PropertyLocation
        {
            PropertyId = 1, Kind = kind, Name = name, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await place.Create(DbContext);
        return place;
    }

    private static ControlSetupElement NewElement(int rolloutId, int setTemplateId, int? placeId) => new()
    {
        ControlRolloutId = rolloutId,
        PropertyId = 1,
        ControlSetTemplateId = setTemplateId,
        PropertyLocationId = placeId,
        LocationKey = placeId ?? 0,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };
}

#pragma warning restore EF1002, EF1003
