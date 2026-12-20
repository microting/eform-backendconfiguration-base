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

// AddControlRuleHits and AddControlOfficeRegistrations: the consequences of an answer and the office's
// registrations of a round, each with a version table.
[TestFixture]
public class ControlStatusEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "ControlRuleHits", "ControlRuleHitVersions", "ControlOfficeRegistrations", "ControlOfficeRegistrationVersions"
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
            Assert.That((int)ControlHitSource.App, Is.EqualTo(1));
            Assert.That((int)ControlHitSource.Office, Is.EqualTo(2));
        });
    }

    [TestCase("ControlRuleHit")]
    [TestCase("ControlOfficeRegistration")]
    public async Task Create_ThenUpdate_CopiesEveryColumnToVersion(string entityName)
    {
        var entity = await CreateFilled(entityName);
        AssertLatestVersionMatches(entity, expectedVersions: 1);

        Change(entity);
        await entity.Update(DbContext);
        AssertLatestVersionMatches(entity, expectedVersions: 2);

        if (entity is ControlRuleHit)
        {
            var version = await DbContext.ControlRuleHitVersions.AsNoTracking()
                .OrderByDescending(v => v.Version).FirstAsync();
            Assert.That(version.Source, Is.EqualTo(ControlHitSource.Office));
            Assert.That(version.Action, Is.EqualTo(FieldRuleAction.SendReminder));
            Assert.That(version.RemindOn, Is.EqualTo(new DateTime(2027, 2, 15)));
        }
    }

    [Test]
    public async Task SecondHitSameCaseFieldRule_IsRefused()
    {
        await NewHit(caseId: 501, fieldId: 7, fieldRuleId: 3).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewHit(caseId: 501, fieldId: 7, fieldRuleId: 3).Create(DbContext));
    }

    [Test]
    public async Task OtherRuleOrFieldOrCase_IsAllowed()
    {
        await NewHit(caseId: 501, fieldId: 7, fieldRuleId: 3).Create(DbContext);
        await NewHit(caseId: 501, fieldId: 7, fieldRuleId: 4).Create(DbContext);
        await NewHit(caseId: 501, fieldId: 7, fieldRuleId: 0).Create(DbContext);
        await NewHit(caseId: 501, fieldId: 8, fieldRuleId: 3).Create(DbContext);
        await NewHit(caseId: 502, fieldId: 7, fieldRuleId: 3).Create(DbContext);

        Assert.That(await DbContext.ControlRuleHits.CountAsync(), Is.EqualTo(5));
    }

    [Test]
    public async Task SecondRegistrationForCase_IsRefused()
    {
        await NewRegistration(caseId: 601).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewRegistration(caseId: 601).Create(DbContext));
    }

    private static ControlRuleHit NewHit(int caseId, int fieldId, int fieldRuleId) => new()
    {
        ControlTaskLinkId = 1,
        PropertyId = 1,
        ComplianceId = 1,
        MicrotingSdkCaseId = caseId,
        FieldId = fieldId,
        FieldRuleId = fieldRuleId,
        Action = FieldRuleAction.CreateFollowUp,
        Source = ControlHitSource.App,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlOfficeRegistration NewRegistration(int caseId) => new()
    {
        MicrotingSdkCaseId = caseId,
        RegisteredByUserId = 1,
        RegisteredByName = "Kontor",
        RegisteredAt = new DateTime(2027, 2, 1, 9, 0, 0),
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    // Every column holds a value other than its default, so a column missing from the version table shows.
    private async Task<PnBase> CreateFilled(string entityName)
    {
        PnBase entity = entityName switch
        {
            "ControlRuleHit" => new ControlRuleHit
            {
                ControlTaskLinkId = 21, PropertyId = 11, ComplianceId = 31, MicrotingSdkCaseId = 41, FieldId = 51,
                FieldRuleId = 61, Action = FieldRuleAction.RequirePhoto, Source = ControlHitSource.App,
                EvidenceMissing = true, AdhocTaskId = 71, RemindOn = new DateTime(2027, 2, 1),
                Text = "Mangler foto", CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlOfficeRegistration" => new ControlOfficeRegistration
            {
                MicrotingSdkCaseId = 42, RegisteredByUserId = 7, RegisteredByName = "Anne Kontor",
                RegisteredAt = new DateTime(2027, 2, 1, 9, 30, 0), Note = "Udført på papir",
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
            case ControlRuleHit hit:
                hit.Action = FieldRuleAction.SendReminder;
                hit.Source = ControlHitSource.Office;
                hit.EvidenceMissing = false;
                hit.AdhocTaskId = 72;
                hit.RemindOn = new DateTime(2027, 2, 15);
                hit.Text = "Afvigelse";
                break;
            case ControlOfficeRegistration registration:
                registration.RegisteredByName = "Bo Kontor";
                registration.Note = "Rettet";
                break;
        }
    }

    // Reflection over the model, as ControlSetEntitiesUTest: every mapped scalar column of the stored entity row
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
        ((System.Collections.IEnumerable)typeof(ControlStatusEntitiesUTest)
            .GetMethod(nameof(RowsOf), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .MakeGenericMethod(type)
            .Invoke(this, new object[] { column, id })!).Cast<object>().ToList();

    private List<T> RowsOf<T>(string column, int id)
        where T : class =>
        DbContext.Set<T>().AsNoTracking().Where(v => EF.Property<int>(v, column) == id).ToList();
}

#pragma warning restore EF1002, EF1003
