/*
The MIT License (MIT)

Copyright (c) 2007 - 2022 Microting A/S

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
using eForm.Infrastructure.Constants;
using Infrastructure.Data.Entities;
using Infrastructure.Enum;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public class WorkerProfileUTest : DbTestFixture
{
    private static WorkerProfile NewProfile(int siteId, string initials) => new()
    {
        SiteId = siteId,
        RoleId = 5,
        HireDate = new DateOnly(2026, 12, 1),
        ReferencePeriodMonths = 4,
        Initials = initials,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    [Test]
    public void WorkerRoles_AreSeededByTheMigration()
    {
        var roles = DbContext.WorkerRoles.AsNoTracking().OrderBy(x => x.SortOrder)
            .Select(x => new { x.Key, x.Name, x.IsLeader, x.WorkflowState }).ToList();

        Assert.That(roles.Select(x => x.Name), Is.EqualTo(new[]
        {
            "Ejer", "Produktionschef", "Driftsleder", "Afsnitsleder", "Medarbejder", "Elev/medhjælper"
        }));
        Assert.That(roles.Single(x => x.Key == "employee").Name, Is.EqualTo("Medarbejder"));
        Assert.That(roles.Where(x => x.IsLeader).Select(x => x.Key),
            Is.EqualTo(new[] { "owner", "production-manager", "operations-manager", "section-manager" }));
        Assert.That(roles.Select(x => x.WorkflowState), Is.All.EqualTo(Constants.WorkflowStates.Created));
    }

    [Test]
    public async Task WorkerProfile_Create_SavesAndWritesVersionRow()
    {
        var profile = NewProfile(101, "ABC");

        await profile.Create(DbContext);

        var saved = DbContext.WorkerProfiles.AsNoTracking().Single();
        var version = DbContext.WorkerProfileVersions.AsNoTracking().Single();

        Assert.Multiple(() =>
        {
            Assert.That(saved.SiteId, Is.EqualTo(101));
            Assert.That(saved.RoleId, Is.EqualTo(5));
            Assert.That(saved.HireDate, Is.EqualTo(new DateOnly(2026, 12, 1)));
            Assert.That(saved.Initials, Is.EqualTo("ABC"));
            Assert.That(version.WorkerProfileId, Is.EqualTo(profile.Id));
            Assert.That(version.SiteId, Is.EqualTo(101));
            Assert.That(version.RoleId, Is.EqualTo(5));
            Assert.That(version.HireDate, Is.EqualTo(new DateOnly(2026, 12, 1)));
            Assert.That(version.ReferencePeriodMonths, Is.EqualTo(4));
            Assert.That(version.Initials, Is.EqualTo("ABC"));
            Assert.That(version.Version, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task WorkerProfile_Create_SameSiteId_ThrowsEvenWhenFirstIsRemoved()
    {
        var first = NewProfile(102, "DEF");
        await first.Create(DbContext);
        await first.Delete(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewProfile(102, "GHI").Create(DbContext));
    }

    [Test]
    public async Task WorkerProfile_Create_SameInitials_Throws_ButManyWithoutInitialsAreAllowed()
    {
        await NewProfile(103, "JKL").Create(DbContext);
        await NewProfile(104, null).Create(DbContext);
        await NewProfile(105, null).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewProfile(106, "JKL").Create(DbContext));
    }

    [Test]
    public async Task WorkerGroupSetting_Create_SavesAndWritesVersionRow_AndTagIdIsUnique()
    {
        var setting = new WorkerGroupSetting
        {
            TagId = 7,
            Description = "Ansvarsområde",
            Kind = WorkerGroupKind.Miljoeteam,
            CreatedByUserId = 1,
            UpdatedByUserId = 1
        };

        await setting.Create(DbContext);

        var version = DbContext.WorkerGroupSettingVersions.AsNoTracking().Single();
        Assert.Multiple(() =>
        {
            Assert.That(version.WorkerGroupSettingId, Is.EqualTo(setting.Id));
            Assert.That(version.TagId, Is.EqualTo(7));
            Assert.That(version.Kind, Is.EqualTo(WorkerGroupKind.Miljoeteam));
            Assert.That(version.Description, Is.EqualTo("Ansvarsområde"));
        });

        await Assert.ThrowsAsync<DbUpdateException>(async () => await new WorkerGroupSetting
        {
            TagId = 7, CreatedByUserId = 1, UpdatedByUserId = 1
        }.Create(DbContext));
    }
}
