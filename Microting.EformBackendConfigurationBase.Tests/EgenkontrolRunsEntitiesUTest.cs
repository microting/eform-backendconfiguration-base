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

// EgenkontrolRuns (E2): a rollout's plan per task, and the three new nullable columns, each copied to its version.
[TestFixture]
public class EgenkontrolRunsEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know these tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "ControlTemplates", "ControlTemplateVersions", "ControlSets", "ControlSetVersions",
        "ControlSetTemplates", "ControlSetTemplateVersions", "ControlRollouts", "ControlRolloutVersions",
        "ControlRolloutProperties", "ControlRolloutPropertyVersions", "ControlRolloutTemplates",
        "ControlRolloutTemplateVersions", "ControlTaskLinks", "ControlTaskLinkVersions"
    };

    protected override void DoSetup()
    {
        DbContext.Database.ExecuteSqlRaw(
            "SET FOREIGN_KEY_CHECKS = 0;" + string.Concat(Tables.Select(t => "TRUNCATE `" + t + "`;")) +
            "SET FOREIGN_KEY_CHECKS = 1;");
    }

    [Test]
    public async Task RolloutTemplate_CreateThenUpdate_CopiesThePlanColumnsToVersion()
    {
        var (rollout, setTemplate) = await NewRolloutAndSetTemplate();
        var row = NewRolloutTemplate(rollout.Id, setTemplate.Id);
        await row.Create(DbContext);

        row.StartDate = new DateTime(2027, 2, 1);
        row.WorkerTagId = 0;
        row.ControlTemplateId = 9;
        row.NoTemplate = true;
        await row.Update(DbContext);

        var versions = await DbContext.ControlRolloutTemplateVersions.AsNoTracking()
            .Where(v => v.ControlRolloutTemplateId == row.Id).OrderBy(v => v.Version).ToListAsync();
        Assert.That(versions, Has.Count.EqualTo(2));
        var first = versions[0];
        var last = versions[1];
        Assert.Multiple(() =>
        {
            Assert.That(first.StartDate, Is.EqualTo(new DateTime(2027, 1, 4)));
            Assert.That(first.WorkerTagId, Is.EqualTo(5));
            Assert.That(first.ControlTemplateId, Is.Null);
            Assert.That(first.NoTemplate, Is.False);
            Assert.That(last.ControlRolloutId, Is.EqualTo(rollout.Id));
            Assert.That(last.ControlSetTemplateId, Is.EqualTo(setTemplate.Id));
            Assert.That(last.StartDate, Is.EqualTo(new DateTime(2027, 2, 1)));
            Assert.That(last.WorkerTagId, Is.EqualTo(0));
            Assert.That(last.ControlTemplateId, Is.EqualTo(9));
            Assert.That(last.NoTemplate, Is.True);
            Assert.That(last.Version, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task SecondRolloutTemplateForSameSetRow_IsRefused()
    {
        var (rollout, setTemplate) = await NewRolloutAndSetTemplate();
        await NewRolloutTemplate(rollout.Id, setTemplate.Id).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewRolloutTemplate(rollout.Id, setTemplate.Id).Create(DbContext));
    }

    [Test]
    public async Task NewColumns_AreCopiedToTheirVersions()
    {
        var (rollout, setTemplate) = await NewRolloutAndSetTemplate();
        setTemplate.AddedInVersion = 2;
        await setTemplate.Update(DbContext);

        var property = new ControlRolloutProperty
        {
            ControlRolloutId = rollout.Id, PropertyId = 3, SeenRunNumber = 4, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await property.Create(DbContext);

        var link = new ControlTaskLink
        {
            ControlRolloutId = rollout.Id, PropertyId = 3, ControlTemplateId = setTemplate.ControlTemplateId,
            LocationKey = 0, Part = ControlTaskPart.Main, Generation = 1, AreaRulePlanningId = 11,
            State = ControlState.NotStarted, WrittenName = "Vandsystem", PlannedStartDate = new DateTime(2027, 3, 1),
            CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await link.Create(DbContext);

        var setTemplateVersion = await DbContext.ControlSetTemplateVersions.AsNoTracking()
            .OrderByDescending(v => v.Version).FirstAsync();
        var propertyVersion = await DbContext.ControlRolloutPropertyVersions.AsNoTracking().SingleAsync();
        var linkVersion = await DbContext.ControlTaskLinkVersions.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(setTemplateVersion.AddedInVersion, Is.EqualTo(2));
            Assert.That(propertyVersion.SeenRunNumber, Is.EqualTo(4));
            Assert.That(linkVersion.PlannedStartDate, Is.EqualTo(new DateTime(2027, 3, 1)));
        });
    }

    private async Task<(ControlRollout, ControlSetTemplate)> NewRolloutAndSetTemplate()
    {
        var template = new ControlTemplate
        {
            CheckListId = 42, Type = ControlTemplateType.ScheduledControl, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await template.Create(DbContext);
        var set = new ControlSet { Name = "Vandrunde", CreatedByUserId = 1, UpdatedByUserId = 1 };
        await set.Create(DbContext);
        var setTemplate = new ControlSetTemplate
        {
            ControlSetId = set.Id, ControlTemplateId = template.Id, SortOrder = 1, AppliesTo = ControlAppliesTo.Property,
            CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await setTemplate.Create(DbContext);
        var rollout = new ControlRollout
        {
            ControlSetId = set.Id, Name = "Vandrunde", DefaultStartDate = new DateTime(2027, 1, 4),
            DefaultWorkerTagId = 3, StartHour = 7, Duration = 1, CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await rollout.Create(DbContext);
        return (rollout, setTemplate);
    }

    private static ControlRolloutTemplate NewRolloutTemplate(int rolloutId, int setTemplateId) => new()
    {
        ControlRolloutId = rolloutId, ControlSetTemplateId = setTemplateId, StartDate = new DateTime(2027, 1, 4),
        WorkerTagId = 5, CreatedByUserId = 1, UpdatedByUserId = 1
    };
}

#pragma warning restore EF1002, EF1003
