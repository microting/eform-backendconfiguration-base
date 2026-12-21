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
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using NUnit.Framework;
using static TailBiteTestData;

// The raw SQL below concatenates only literals, table names, and the session sql_mode read back from the server.
#pragma warning disable EF1002, EF1003

// SharedAreasHalebid: Halebid points at the shared places. It empties every TailBite* table, drops TailBiteLocations,
// renames LocationId to PropertyLocationId with a Restrict FK to PropertyLocations, and adds a unique
// PropertyLocations.QrCode. No other table may change, and the legacy Halebid flow (area 5, AreaRules.TailBite) keeps
// every row. Each test starts at AddControlReports.
[TestFixture]
public class SharedAreasHalebidMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-shared-areas-halebid-migration-tests";

    protected override string MigrationName => "SharedAreasHalebid";

    private const string QrCodeIndexRow = "PropertyLocations|idx|IX_PropertyLocations_QrCode|";

    // Every TailBite* table before the migration, with its version table.
    private static readonly string[] TailBiteTables =
    {
        "TailBiteOutbreakLinks", "TailBiteOutbreakLinkVersions",
        "TailBiteAssessmentActions", "TailBiteAssessmentActionVersions",
        "TailBiteRiskAssessments", "TailBiteRiskAssessmentVersions",
        "TailBiteOutbreaks", "TailBiteOutbreakVersions",
        "TailBiteRules", "TailBiteRuleVersions",
        "TailBiteRegistrationActions", "TailBiteRegistrationActionVersions",
        "TailBiteRegistrationPhotos", "TailBiteRegistrationPhotoVersions",
        "TailBiteRegistrationLocations", "TailBiteRegistrationLocationVersions",
        "TailBiteRegistrations", "TailBiteRegistrationVersions",
        "TailBiteActionTypes", "TailBiteActionTypeVersions",
        "TailBiteOccupancies", "TailBiteOccupancyVersions",
        "TailBiteLocations", "TailBiteLocationVersions",
        "TailBiteProperties", "TailBitePropertyVersions"
    };

    private static readonly string[] DroppedTables = { "TailBiteLocations", "TailBiteLocationVersions" };

    // The legacy Halebid flow: area "05. Halebid", its AreaRules with TailBite = 1, their plannings, sites and
    // compliances. Plus a shared place: the migration only adds an index to PropertyLocations, never changes a row.
    private static readonly string[] LegacyHalebidTables =
        { "Areas", "AreaTranslations", "AreaRules", "AreaRulePlannings", "PlanningSites", "Compliances", "PropertyLocations" };

    private static bool IsTailBiteOrQrCodeIndex(string row) =>
        row.StartsWith("TailBite", StringComparison.Ordinal) || row.StartsWith(QrCodeIndexRow, StringComparison.Ordinal);

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_FollowsAddControlReports()
    {
        Assert.That(_previousMigration, Does.EndWith("_AddControlReports"));
    }

    [Test]
    public void Migration_EmptiesEveryTailBiteTable_AndItsVersions()
    {
        WithRawSession(() =>
        {
            foreach (var table in TailBiteTables)
            {
                _dbContext.Database.ExecuteSqlRaw("INSERT INTO `" + table + "` () VALUES ()");
            }
        });
        Assert.That(TailBiteTables.Select(Count), Is.All.GreaterThan(0));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var table in TailBiteTables.Except(DroppedTables))
            {
                Assert.That(Count(table), Is.Zero, table);
            }
        });
    }

    [Test]
    public void Migration_DropsTailBiteLocations()
    {
        Assert.That(ExistingTables(DroppedTables), Is.EquivalentTo(DroppedTables));

        MigrateTo(_migrationUnderTest);

        Assert.That(ExistingTables(DroppedTables), Is.Empty);
    }

    [TestCase("TailBiteRegistrationLocations")]
    [TestCase("TailBiteOccupancies")]
    [TestCase("TailBiteRules")]
    [TestCase("TailBiteOutbreaks")]
    public void Migration_PropertyLocationId_HasRestrictFk(string table)
    {
        MigrateTo(_migrationUnderTest);

        var rules = Strings(
            "SELECT rc.DELETE_RULE FROM information_schema.REFERENTIAL_CONSTRAINTS rc " +
            "JOIN information_schema.KEY_COLUMN_USAGE k ON k.CONSTRAINT_SCHEMA = rc.CONSTRAINT_SCHEMA " +
            "AND k.CONSTRAINT_NAME = rc.CONSTRAINT_NAME AND k.TABLE_NAME = rc.TABLE_NAME " +
            "WHERE rc.CONSTRAINT_SCHEMA = DATABASE() AND rc.TABLE_NAME = '" + table + "' " +
            "AND rc.REFERENCED_TABLE_NAME = 'PropertyLocations' AND k.COLUMN_NAME = 'PropertyLocationId'");

        Assert.Multiple(() =>
        {
            Assert.That(rules, Is.EqualTo(new[] { "RESTRICT" }));
            Assert.That(Columns(table), Does.Contain("PropertyLocationId").And.No.Contain("LocationId"));
            Assert.That(Columns(VersionTable(table)), Does.Contain("PropertyLocationId").And.No.Contain("LocationId"));
        });
    }

    [Test]
    public async Task Migration_QrCode_UniqueAllowsManyNulls_RefusesDuplicate()
    {
        MigrateTo(_migrationUnderTest);
        var code = Guid.NewGuid().ToString("N");

        await NewPlace(null);
        await NewPlace(null);
        await NewPlace(code);

        await Assert.ThrowsAsync<DbUpdateException>(async () => await NewPlace(code));
    }

    [Test]
    public async Task Migration_OpenKey_StillOneOpenOutbreakPerArea()
    {
        MigrateTo(_migrationUnderTest);
        var stable = await NewPlace(null);
        var other = await NewPlace(null);

        var first = Open(stable.Id);
        await first.Create(_dbContext);
        await Open(other.Id).Create(_dbContext);
        await Assert.ThrowsAsync<DbUpdateException>(async () => await CreateDetached(Open(stable.Id)));

        first.ClosedAt = new DateTime(2026, 10, 5, 0, 0, 0, DateTimeKind.Utc);
        first.ClosedBySiteId = 7;
        await first.Update(_dbContext);
        await CreateDetached(Open(stable.Id));

        Assert.That(Scalar("SELECT COUNT(*) FROM `TailBiteOutbreaks` WHERE `OpenKey` = " + stable.Id), Is.EqualTo(1));
    }

    [Test]
    public void Migration_LegacyHalebidRows_Unchanged()
    {
        InsertLegacyHalebidRows();
        var before = LegacyHalebidTables.ToDictionary(t => t, Dump);
        Assert.That(before.Values.Select(rows => rows.Count), Is.All.GreaterThan(0));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var table in LegacyHalebidTables)
            {
                Assert.That(Dump(table), Is.EqualTo(before[table]), table);
            }
        });
    }

    [Test]
    public void Migration_OtherTables_SchemaUnchanged()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Where(r => !IsTailBiteOrQrCodeIndex(r)),
                Is.EquivalentTo(after.Where(r => !IsTailBiteOrQrCodeIndex(r))));
            Assert.That(before.Where(r => r.StartsWith(QrCodeIndexRow, StringComparison.Ordinal)), Is.Empty);
            Assert.That(after.Where(r => r.StartsWith(QrCodeIndexRow, StringComparison.Ordinal)),
                Is.EqualTo(new[] { QrCodeIndexRow + "0|1|QrCode" }));
        });
    }

    [Test]
    public void Down_RestoresTheSchema()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();

        MigrateTo(_previousMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));

        MigrateTo(_migrationUnderTest);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    private static string VersionTable(string table) => table switch
    {
        "TailBiteOccupancies" => "TailBiteOccupancyVersions",
        _ => table[..^1] + "Versions"
    };

    // The database is only at SharedAreasHalebid, so the row is inserted with the columns that exist there: saving a
    // PropertyLocation through EF would also write the later AreaTypeId column. A duplicate QrCode is rethrown as the
    // DbUpdateException that EF's SaveChanges would have thrown. Each insert gets a fresh context and connection.
    private async Task<PropertyLocation> NewPlace(string qrCode)
    {
        await using var context = CreateContext();
        await context.Database.OpenConnectionAsync();
        try
        {
            await context.Database.ExecuteSqlAsync(
                $"INSERT INTO `PropertyLocations` (`PropertyId`, `ParentId`, `Kind`, `Name`, `SortOrder`, `QrCode`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) VALUES (1, NULL, 1, 'Stald 1', 0, {qrCode}, '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
            await using var command = context.Database.GetDbConnection().CreateCommand();
            command.CommandText = "SELECT LAST_INSERT_ID()";
            return new PropertyLocation { Id = Convert.ToInt32(await command.ExecuteScalarAsync()) };
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            // Only a duplicate key becomes the DbUpdateException the tests expect; any other error stays as it is.
            throw new DbUpdateException(ex.Message, ex);
        }
    }

    private async Task CreateDetached(TailBiteOutbreak outbreak)
    {
        await using var context = CreateContext();
        await outbreak.Create(context);
    }

    private int Count(string table) => Convert.ToInt32(Scalar("SELECT COUNT(*) FROM `" + table + "`"));

    private List<string> ExistingTables(IEnumerable<string> tables) => Strings(
        "SELECT TABLE_NAME FROM information_schema.TABLES WHERE table_schema = DATABASE() AND TABLE_NAME IN (" +
        string.Join(", ", tables.Select(t => "'" + t + "'")) + ")");

    private List<string> Columns(string table) => Strings(
        "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
        "AND table_name = '" + table + "' ORDER BY ORDINAL_POSITION");

    // Every column of every row, in column order, as text: a changed value or a lost row shows.
    private List<string> Dump(string table)
    {
        var row = string.Join(", ", Columns(table).Select(c => "COALESCE(CAST(`" + c + "` AS CHAR), '<null>')"));
        return Strings("SELECT CONCAT_WS('|', " + row + ") FROM `" + table + "` ORDER BY `Id`");
    }

    private void InsertLegacyHalebidRows() => WithRawSession(() =>
    {
        const string audit = "'2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1";
        const string auditColumns = "`CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`";
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `Areas` (`Id`, `Type`, `ItemPlanningTagId`, `IsFarm`, `IsDisabled`, " + auditColumns + ") " +
            "VALUES (5, 5, 0, 1, 0, " + audit + ")");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AreaTranslations` (`Id`, `AreaId`, `Name`, `Description`, `LanguageId`, " + auditColumns + ") " +
            "VALUES (51, 5, '05. Halebid', 'Halebid og risikovurdering', 1, " + audit + ")");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AreaRules` (`Id`, `AreaId`, `PropertyId`, `EformId`, `EformName`, `FolderId`, `FolderName`, " +
            "`TailBite`, " + auditColumns + ") VALUES (52, 5, 1, 1412, '05. Halebid og risikovurdering', 3, 'Stald 1', 1, " +
            audit + ")");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AreaRulePlannings` (`Id`, `AreaRuleId`, `AreaId`, `PropertyId`, " + auditColumns + ") " +
            "VALUES (53, 52, 5, 1, " + audit + ")");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `PlanningSites` (`Id`, `AreaRulePlanningsId`, `SiteId`, `AreaRuleId`, `AreaId`, `Status`, " +
            auditColumns + ") VALUES (54, 53, 7, 52, 5, 70, " + audit + ")");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `Compliances` (`Id`, `ItemName`, `AreaId`, `AreaName`, `PlanningId`, `PropertyId`, `Deadline`, " +
            "`StartDate`, `MicrotingSdkCaseId`, `MicrotingSdkeFormId`, `PlanningCaseSiteId`, `CheckListSiteId`, " +
            "`MovedToExpiredFolder`, " + auditColumns + ") VALUES (55, 'Stald 1', 5, '05. Halebid', 53, 1, " +
            "'2026-03-10 00:00:00', '2026-03-01 00:00:00', 1, 1412, 1, 1, 0, " + audit + ")");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `PropertyLocations` (`PropertyId`, `ParentId`, `Kind`, `Name`, `SortOrder`, `QrCode`, " +
            auditColumns + ") VALUES (1, NULL, 1, 'Stald 1', 2, '" + Guid.NewGuid().ToString("N") + "', " + audit + ")");
    });

    // As SharedCalendarMigrationUTest: one connection, FK checks off so the rows need no parents, and a relaxed
    // sql_mode so omitted NOT NULL columns take implicit defaults. Both settings are put back afterwards.
    private void WithRawSession(Action insert)
    {
        _dbContext.Database.OpenConnection();
        try
        {
            var previousSqlMode = (string)Scalar("SELECT @@SESSION.sql_mode");
            try
            {
                _dbContext.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 0");
                _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = ''");
                insert();
            }
            finally
            {
                try
                {
                    _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = '" + previousSqlMode + "'");
                }
                finally
                {
                    _dbContext.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 1");
                }
            }
        }
        finally
        {
            _dbContext.Database.CloseConnection();
        }
    }
}

#pragma warning restore EF1002, EF1003
