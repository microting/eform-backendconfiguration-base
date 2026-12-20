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

// AddControlTemplates: folders, templates, field keys, field rules and translation markers, each with a version table.
[TestFixture]
public class ControlTemplateEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "ControlFolders", "ControlFolderVersions", "ControlTemplates", "ControlTemplateVersions",
        "ControlTemplateFields", "ControlTemplateFieldVersions", "FieldRules", "FieldRuleVersions",
        "ControlTranslationEdits", "ControlTranslationEditVersions"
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
            Assert.That((int)ControlTemplateType.ScheduledControl, Is.EqualTo(1));
            Assert.That((int)ControlTemplateType.Logbook, Is.EqualTo(2));
            Assert.That((int)ControlTemplateType.BoardTask, Is.EqualTo(3));
            Assert.That((int)FieldRuleCondition.Equals, Is.EqualTo(1));
            Assert.That((int)FieldRuleCondition.NotEquals, Is.EqualTo(2));
            Assert.That((int)FieldRuleCondition.BelowMin, Is.EqualTo(3));
            Assert.That((int)FieldRuleCondition.AboveMax, Is.EqualTo(4));
            Assert.That((int)FieldRuleCondition.OutsideLimits, Is.EqualTo(5));
            Assert.That((int)FieldRuleAction.RequirePhoto, Is.EqualTo(1));
            Assert.That((int)FieldRuleAction.RequireComment, Is.EqualTo(2));
            Assert.That((int)FieldRuleAction.CreateFollowUp, Is.EqualTo(3));
            Assert.That((int)FieldRuleAction.SendReminder, Is.EqualTo(4));
            Assert.That((int)ControlTextKind.TemplateName, Is.EqualTo(1));
            Assert.That((int)ControlTextKind.TemplateDescription, Is.EqualTo(2));
            Assert.That((int)ControlTextKind.FieldLabel, Is.EqualTo(3));
            Assert.That((int)ControlTextKind.FieldDescription, Is.EqualTo(4));
            Assert.That((int)ControlTextKind.OptionText, Is.EqualTo(5));
        });
    }

    [TestCase("ControlFolder")]
    [TestCase("ControlTemplate")]
    [TestCase("ControlTemplateField")]
    [TestCase("FieldRule")]
    [TestCase("ControlTranslationEdit")]
    public async Task Create_ThenUpdate_CopiesEveryColumnToVersion(string entityName)
    {
        var entity = await CreateFilled(entityName);
        AssertLatestVersionMatches(entity, expectedVersions: 1);

        Change(entity);
        await entity.Update(DbContext);
        AssertLatestVersionMatches(entity, expectedVersions: 2);

        if (entity is FieldRule)
        {
            var version = await DbContext.FieldRuleVersions.AsNoTracking()
                .OrderByDescending(v => v.Version).FirstAsync();
            Assert.That(version.Condition, Is.EqualTo(FieldRuleCondition.AboveMax));
            Assert.That(version.Action, Is.EqualTo(FieldRuleAction.CreateFollowUp));
        }
    }

    [TestCase("ControlFolder")]
    [TestCase("ControlTemplate")]
    public async Task SecondSourceKey_IsRefused(string entityName)
    {
        if (entityName == "ControlFolder")
        {
            await NewFolder("folder.hygiene").Create(DbContext);
            await Assert.ThrowsAsync<DbUpdateException>(async () => await NewFolder("folder.hygiene").Create(DbContext));
        }
        else
        {
            await NewTemplate("template.cleaning").Create(DbContext);
            await Assert.ThrowsAsync<DbUpdateException>(async () => await NewTemplate("template.cleaning").Create(DbContext));
        }
    }

    [Test]
    public async Task TwoNullSourceKeys_AreAllowed()
    {
        await NewFolder(null).Create(DbContext);
        await NewFolder(null).Create(DbContext);
        await NewTemplate(null).Create(DbContext);
        await NewTemplate(null).Create(DbContext);

        Assert.That(await DbContext.ControlFolders.CountAsync(), Is.EqualTo(2));
        Assert.That(await DbContext.ControlTemplates.CountAsync(), Is.EqualTo(2));
    }

    [Test]
    public async Task SecondFieldKey_InSameTemplate_IsRefused()
    {
        var template = NewTemplate(null);
        await template.Create(DbContext);
        await NewField(template.Id, "temperature", 10).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewField(template.Id, "temperature", 11).Create(DbContext));
    }

    [Test]
    public async Task SameFieldKey_InAnotherTemplate_IsAllowed()
    {
        var first = NewTemplate(null);
        await first.Create(DbContext);
        var second = NewTemplate(null);
        await second.Create(DbContext);

        await NewField(first.Id, "temperature", 10).Create(DbContext);
        await NewField(second.Id, "temperature", 20).Create(DbContext);

        Assert.That(await DbContext.ControlTemplateFields.CountAsync(f => f.FieldKey == "temperature"), Is.EqualTo(2));
    }

    [Test]
    public async Task SecondTranslationMarker_IsRefused()
    {
        var template = NewTemplate(null);
        await template.Create(DbContext);
        await NewMarker(template.Id).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewMarker(template.Id).Create(DbContext));
    }

    private static ControlFolder NewFolder(string sourceKey) => new()
    {
        Name = "Hygiejne",
        SourceKey = sourceKey,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlTemplate NewTemplate(string sourceKey) => new()
    {
        CheckListId = 42,
        Type = ControlTemplateType.ScheduledControl,
        SourceKey = sourceKey,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlTemplateField NewField(int templateId, string fieldKey, int fieldId) => new()
    {
        ControlTemplateId = templateId,
        FieldId = fieldId,
        FieldKey = fieldKey,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlTranslationEdit NewMarker(int templateId) => new()
    {
        ControlTemplateId = templateId,
        LanguageId = 2,
        TextKind = ControlTextKind.FieldLabel,
        SubjectId = 77,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    // Every column holds a value other than its default, so a column missing from the version table shows.
    private async Task<PnBase> CreateFilled(string entityName)
    {
        var parent = new ControlFolder { Name = "Drift", SortOrder = 1, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await parent.Create(DbContext);
        var template = new ControlTemplate
        {
            CheckListId = 4711,
            ControlFolderId = parent.Id,
            Type = ControlTemplateType.Logbook,
            IsLocked = true,
            SourceKey = "microting.cleaning",
            SourceVersion = 3,
            SourceTemplateId = 9,
            PublishClaimedAt = new DateTime(2026, 12, 16, 8, 30, 0),
            CreatedByUserId = 5,
            UpdatedByUserId = 6
        };
        if (entityName != "ControlFolder")
        {
            await template.Create(DbContext);
        }

        PnBase entity = entityName switch
        {
            "ControlFolder" => new ControlFolder
            {
                Name = "Hygiejne", ParentId = parent.Id, SortOrder = 7, IsLocked = true,
                SourceKey = "microting.hygiene", CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlTemplate" => template,
            "ControlTemplateField" => new ControlTemplateField
            {
                ControlTemplateId = template.Id, FieldId = 123, FieldKey = "temperature",
                SourceFieldKey = "temp", RetiredInVersion = 2, CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "FieldRule" => new FieldRule
            {
                FieldId = 123, Condition = FieldRuleCondition.AboveMax, ConditionValue = "4.5",
                Action = FieldRuleAction.CreateFollowUp, ActionValue = "14", DisplayIndex = 3,
                CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlTranslationEdit" => new ControlTranslationEdit
            {
                ControlTemplateId = template.Id, LanguageId = 2, TextKind = ControlTextKind.OptionText,
                SubjectId = 88, CreatedByUserId = 5, UpdatedByUserId = 6
            },
            _ => throw new ArgumentOutOfRangeException(nameof(entityName))
        };
        if (entityName != "ControlTemplate")
        {
            await entity.Create(DbContext);
        }

        return entity;
    }

    private static void Change(PnBase entity)
    {
        entity.UpdatedByUserId = 8;
        switch (entity)
        {
            case ControlFolder folder:
                folder.Name = "Hygiejne og rengøring";
                folder.SortOrder = 9;
                break;
            case ControlTemplate template:
                template.CheckListId = 4712;
                template.SourceVersion = 4;
                break;
            case ControlTemplateField field:
                field.FieldId = 124;
                field.RetiredInVersion = 3;
                break;
            case FieldRule rule:
                rule.ConditionValue = "5.5";
                rule.DisplayIndex = 4;
                break;
            case ControlTranslationEdit marker:
                marker.SubjectId = 89;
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

    private System.Collections.Generic.List<object> Rows(Type type, string column, int id) =>
        ((System.Collections.IEnumerable)typeof(ControlTemplateEntitiesUTest)
            .GetMethod(nameof(RowsOf), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .MakeGenericMethod(type)
            .Invoke(this, new object[] { column, id })!).Cast<object>().ToList();

    private System.Collections.Generic.List<T> RowsOf<T>(string column, int id)
        where T : class =>
        DbContext.Set<T>().AsNoTracking().Where(v => EF.Property<int>(v, column) == id).ToList();
}

#pragma warning restore EF1002, EF1003
