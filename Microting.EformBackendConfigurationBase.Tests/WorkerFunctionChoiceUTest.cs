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

using System.Linq;
using System.Threading.Tasks;
using WorkflowStates = eForm.Infrastructure.Constants.Constants.WorkflowStates;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literal table names.
#pragma warning disable EF1002, EF1003

// WorkerFunctionChoices (Compliance (ny) R17b): a worker's own choice for a function, where it differs from the role
// standard, with its version table.
[TestFixture]
public class WorkerFunctionChoiceUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables = { "WorkerFunctionChoices", "WorkerFunctionChoiceVersions" };

    protected override void DoSetup()
    {
        DbContext.Database.ExecuteSqlRaw(string.Concat(Tables.Select(t => "TRUNCATE `" + t + "`;")));
    }

    private static WorkerFunctionChoice NewChoice(int siteId, string function, bool enabled) => new()
    {
        SiteId = siteId,
        Function = function,
        Enabled = enabled,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    [Test]
    public async Task Create_SavesAndWritesVersionRow()
    {
        var choice = NewChoice(101, "chemical", enabled: false);

        await choice.Create(DbContext);

        var saved = await DbContext.WorkerFunctionChoices.AsNoTracking().SingleAsync();
        var version = await DbContext.WorkerFunctionChoiceVersions.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(saved.SiteId, Is.EqualTo(101));
            Assert.That(saved.Function, Is.EqualTo("chemical"));
            Assert.That(saved.Enabled, Is.False);
            Assert.That(saved.WorkflowState, Is.EqualTo(WorkflowStates.Created));
            Assert.That(version.WorkerFunctionChoiceId, Is.EqualTo(choice.Id));
            Assert.That(version.SiteId, Is.EqualTo(101));
            Assert.That(version.Function, Is.EqualTo("chemical"));
            Assert.That(version.Enabled, Is.False);
            Assert.That(version.Version, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task Update_WritesTheNewValueToANewVersionRow()
    {
        var choice = NewChoice(102, "adhoc", enabled: false);
        await choice.Create(DbContext);

        choice.Enabled = true;
        await choice.Update(DbContext);

        var versions = await DbContext.WorkerFunctionChoiceVersions.AsNoTracking()
            .Where(v => v.WorkerFunctionChoiceId == choice.Id).OrderBy(v => v.Version).ToListAsync();
        Assert.Multiple(() =>
        {
            Assert.That(versions.Select(v => v.Version), Is.EqualTo(new[] { 1, 2 }));
            Assert.That(versions.Select(v => v.Enabled), Is.EqualTo(new[] { false, true }));
        });
    }

    [Test]
    public async Task SecondChoiceSameSiteAndFunction_IsRefused_EvenWhenTheFirstIsRemoved()
    {
        var choice = NewChoice(103, "archive", enabled: true);
        await choice.Create(DbContext);
        await choice.Delete(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewChoice(103, "archive", enabled: false).Create(DbContext));
        DbContext.ChangeTracker.Clear();

        var removed = await DbContext.WorkerFunctionChoices.SingleAsync();
        Assert.That(removed.WorkflowState, Is.EqualTo(WorkflowStates.Removed));
        removed.WorkflowState = WorkflowStates.Created;
        await removed.Update(DbContext);

        var revived = await DbContext.WorkerFunctionChoices.AsNoTracking().SingleAsync();
        Assert.Multiple(() =>
        {
            Assert.That(revived.Id, Is.EqualTo(choice.Id));
            Assert.That(revived.WorkflowState, Is.EqualTo(WorkflowStates.Created));
            Assert.That(revived.Version, Is.EqualTo(3));
        });
    }

    [Test]
    public async Task OtherSiteOrFunction_IsAllowed()
    {
        await NewChoice(104, "adhoc", enabled: false).Create(DbContext);
        await NewChoice(104, "chemical", enabled: false).Create(DbContext);
        await NewChoice(105, "adhoc", enabled: true).Create(DbContext);

        Assert.That(await DbContext.WorkerFunctionChoices.CountAsync(), Is.EqualTo(3));
    }
}

#pragma warning restore EF1002, EF1003
