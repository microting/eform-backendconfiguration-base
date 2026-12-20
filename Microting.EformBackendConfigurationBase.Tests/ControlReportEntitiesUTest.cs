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

// AddControlReports: the saved control reports and the archive file kept per report, property and year, each with
// a version table.
[TestFixture]
public class ControlReportEntitiesUTest : DbTestFixture
{
    // DbTestFixture's clean-up list does not know the new tables; empty them here before each test.
    private static readonly string[] Tables =
    {
        "ControlReports", "ControlReportVersions", "ControlReportFiles", "ControlReportFileVersions"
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
            Assert.That((int)ControlReportPeriodKind.YearToDate, Is.EqualTo(1));
            Assert.That((int)ControlReportPeriodKind.CalendarYear, Is.EqualTo(2));
            Assert.That((int)ControlReportPeriodKind.Free, Is.EqualTo(3));
            Assert.That((int)ControlReportDateFormat.DayMonthName, Is.EqualTo(1));
            Assert.That((int)ControlReportDateFormat.WeekdayDate, Is.EqualTo(2));
            Assert.That((int)ControlReportDateFormat.Date, Is.EqualTo(3));
            Assert.That((int)ControlReportTableLayout.DatesInColumns, Is.EqualTo(1));
            Assert.That((int)ControlReportTableLayout.DatesInRows, Is.EqualTo(2));
            Assert.That((int)ControlReportOrientation.Portrait, Is.EqualTo(1));
            Assert.That((int)ControlReportOrientation.Landscape, Is.EqualTo(2));
            Assert.That((int)ControlReportContent.None, Is.EqualTo(0));
            Assert.That((int)ControlReportContent.KeyFigures, Is.EqualTo(1));
            Assert.That((int)ControlReportContent.SubControls, Is.EqualTo(2));
            Assert.That((int)ControlReportContent.CommentsAndReminders, Is.EqualTo(4));
            Assert.That((int)ControlReportContent.Deviations, Is.EqualTo(8));
            Assert.That((int)ControlReportContent.ImageAppendix, Is.EqualTo(16));
        });
    }

    [TestCase("ControlReport")]
    [TestCase("ControlReportFile")]
    public async Task Create_ThenUpdate_CopiesEveryColumnToVersion(string entityName)
    {
        var entity = await CreateFilled(entityName);
        AssertLatestVersionMatches(entity, expectedVersions: 1);

        Change(entity);
        await entity.Update(DbContext);
        AssertLatestVersionMatches(entity, expectedVersions: 2);
    }

    [Test]
    public async Task SecondFileSameReportPropertyYear_IsRefused()
    {
        await NewFile(reportId: 1, propertyId: 2, year: 2027).Create(DbContext);

        await Assert.ThrowsAsync<DbUpdateException>(async () =>
            await NewFile(reportId: 1, propertyId: 2, year: 2027).Create(DbContext));
    }

    [Test]
    public async Task OtherReportOrPropertyOrYear_IsAllowed()
    {
        await NewFile(reportId: 1, propertyId: 2, year: 2027).Create(DbContext);
        await NewFile(reportId: 2, propertyId: 2, year: 2027).Create(DbContext);
        await NewFile(reportId: 1, propertyId: 3, year: 2027).Create(DbContext);
        await NewFile(reportId: 1, propertyId: 2, year: 2028).Create(DbContext);

        Assert.That(await DbContext.ControlReportFiles.CountAsync(), Is.EqualTo(4));
    }

    [Test]
    public async Task Content_FlagsRoundTrip()
    {
        const ControlReportContent content = ControlReportContent.KeyFigures | ControlReportContent.Deviations |
                                             ControlReportContent.ImageAppendix;
        var report = NewReport();
        report.Content = content;
        await report.Create(DbContext);

        var stored = await DbContext.ControlReports.AsNoTracking().SingleAsync(r => r.Id == report.Id);

        Assert.Multiple(() =>
        {
            Assert.That(stored.Content, Is.EqualTo(content));
            Assert.That((int)stored.Content, Is.EqualTo(25));
            Assert.That(stored.Content.HasFlag(ControlReportContent.SubControls), Is.False);
        });
    }

    [Test]
    public async Task NullablesAndDefaults_RoundTrip()
    {
        var report = NewReport();
        await report.Create(DbContext);

        var stored = await DbContext.ControlReports.AsNoTracking().SingleAsync(r => r.Id == report.Id);

        Assert.Multiple(() =>
        {
            Assert.That(stored.PropertyIdsJson, Is.Null, "null means every property");
            Assert.That(stored.ExcludedTemplateIdsJson, Is.Null, "null means none excluded");
            Assert.That(stored.ControlFolderId, Is.Null);
            Assert.That(stored.PeriodYear, Is.Null);
            Assert.That(stored.PeriodFrom, Is.Null);
            Assert.That(stored.PeriodTo, Is.Null);
            Assert.That(stored.NextRunOn, Is.Null);
            Assert.That(stored.ClaimedAt, Is.Null);
            Assert.That(stored.AutoUpdate, Is.False);
        });
    }

    private static ControlReport NewReport() => new()
    {
        ControlSetId = 1,
        Name = "Kontrolrapport",
        ArchiveFolderId = 1,
        PeriodKind = ControlReportPeriodKind.YearToDate,
        DateFormat = ControlReportDateFormat.Date,
        TableLayout = ControlReportTableLayout.DatesInColumns,
        Orientation = ControlReportOrientation.Portrait,
        Content = ControlReportContent.KeyFigures,
        LanguageId = 1,
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    private static ControlReportFile NewFile(int reportId, int propertyId, int year) => new()
    {
        ControlReportId = reportId,
        PropertyId = propertyId,
        Year = year,
        FileId = 1,
        LastCutOff = new DateTime(year, 1, 31),
        CreatedByUserId = 1,
        UpdatedByUserId = 1
    };

    // Every column holds a value other than its default, so a column missing from the version table shows.
    private async Task<PnBase> CreateFilled(string entityName)
    {
        PnBase entity = entityName switch
        {
            "ControlReport" => new ControlReport
            {
                ControlSetId = 21, Name = "Kontrol af legepladser", ArchiveFolderId = 31,
                PropertyIdsJson = "[1,2,3]", ExcludedTemplateIdsJson = "[4,5]", ControlFolderId = 41,
                PeriodKind = ControlReportPeriodKind.Free, PeriodYear = 2027,
                PeriodFrom = new DateTime(2027, 1, 1), PeriodTo = new DateTime(2027, 6, 30),
                DateFormat = ControlReportDateFormat.WeekdayDate, TableLayout = ControlReportTableLayout.DatesInRows,
                Orientation = ControlReportOrientation.Landscape,
                Content = ControlReportContent.SubControls | ControlReportContent.CommentsAndReminders,
                AutoUpdate = true, NextRunOn = new DateTime(2027, 2, 1), ClaimedAt = new DateTime(2027, 2, 1, 3, 0, 0),
                LanguageId = 2, CreatedByUserId = 5, UpdatedByUserId = 6
            },
            "ControlReportFile" => new ControlReportFile
            {
                ControlReportId = 21, PropertyId = 11, Year = 2027, FileId = 51, UpdateCount = 3,
                LastCutOff = new DateTime(2027, 3, 31), ClosedAt = new DateTime(2028, 1, 2, 4, 0, 0),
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
            case ControlReport report:
                report.Name = "Omdøbt";
                report.PropertyIdsJson = null;
                report.PeriodKind = ControlReportPeriodKind.CalendarYear;
                report.Content = ControlReportContent.ImageAppendix;
                report.AutoUpdate = false;
                report.NextRunOn = null;
                report.ClaimedAt = null;
                break;
            case ControlReportFile file:
                file.FileId = 52;
                file.UpdateCount = 4;
                file.LastCutOff = new DateTime(2027, 4, 30);
                file.ClosedAt = null;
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
        ((System.Collections.IEnumerable)typeof(ControlReportEntitiesUTest)
            .GetMethod(nameof(RowsOf), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .MakeGenericMethod(type)
            .Invoke(this, new object[] { column, id })!).Cast<object>().ToList();

    private List<T> RowsOf<T>(string column, int id)
        where T : class =>
        DbContext.Set<T>().AsNoTracking().Where(v => EF.Property<int>(v, column) == id).ToList();
}

#pragma warning restore EF1002, EF1003
