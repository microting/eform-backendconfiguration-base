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
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The raw SQL below concatenates only literals, table names, and the session sql_mode read back from the server.
#pragma warning disable EF1002, EF1003

// SharedAreasKemi: Kemi's places become shared areas. It empties the Kemi inventory (alert logs, stock entries,
// placements and their versions), drops ChemicalLocations, renames ChemicalPlacements.LocationId to PropertyLocationId
// with a Restrict FK to PropertyLocations, and adds ChemicalPlaceDetails with a unique PropertyLocationId. Kemi's
// settings and worker permissions keep their rows, and no other table changes. Each test starts at
// WorkerProfilesAndRoles.
[TestFixture]
public class SharedAreasKemiMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-shared-areas-kemi-migration-tests";

    protected override string MigrationName => "SharedAreasKemi";

    private static readonly string[] EmptiedTables =
    {
        "ChemicalAlertLogs", "ChemicalAlertLogVersions",
        "ChemicalStockEntries", "ChemicalStockEntryVersions",
        "ChemicalPlacements", "ChemicalPlacementVersions"
    };

    private static readonly string[] DroppedTables = { "ChemicalLocations", "ChemicalLocationVersions" };

    private static readonly string[] NewTables = { "ChemicalPlaceDetails", "ChemicalPlaceDetailVersions" };

    // Kemi tables that keep their rows, and shared or other-module tables the migration must not touch.
    private static readonly string[] KeptTables =
    {
        "ChemicalPropertySettings", "ChemicalPropertySettingsVersions",
        "ChemicalWorkerPermissions", "ChemicalWorkerPermissionVersions",
        "PropertyLocations", "PropertyLocationModules", "TailBiteOccupancies", "Areas", "AreaRules"
    };

    private static bool IsChangedByKemi(string row) =>
        row.StartsWith("ChemicalPlacement", StringComparison.Ordinal)
        || row.StartsWith("ChemicalLocation", StringComparison.Ordinal)
        || row.StartsWith("ChemicalPlaceDetail", StringComparison.Ordinal);

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_FollowsWorkerProfilesAndRoles()
    {
        Assert.That(_previousMigration, Does.EndWith("_WorkerProfilesAndRoles"));
    }

    [Test]
    public void Migration_EmptiesOnlyTheKemiInventory()
    {
        WithRawSession(() =>
        {
            foreach (var table in EmptiedTables.Concat(DroppedTables).Concat(KeptTables))
            {
                _dbContext.Database.ExecuteSqlRaw("INSERT INTO `" + table + "` () VALUES ()");
            }
        });
        var kept = KeptTables.ToDictionary(t => t, Dump);
        Assert.That(EmptiedTables.Concat(KeptTables).Select(Count), Is.All.GreaterThan(0));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var table in EmptiedTables)
            {
                Assert.That(Count(table), Is.Zero, table);
            }

            foreach (var table in KeptTables)
            {
                Assert.That(Dump(table), Is.EqualTo(kept[table]), table);
            }
        });
    }

    [Test]
    public void Migration_DropsChemicalLocations_AddsChemicalPlaceDetails()
    {
        Assert.That(ExistingTables(DroppedTables), Is.EquivalentTo(DroppedTables));
        Assert.That(ExistingTables(NewTables), Is.Empty);

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            Assert.That(ExistingTables(DroppedTables), Is.Empty);
            Assert.That(ExistingTables(NewTables), Is.EquivalentTo(NewTables));
            Assert.That(Columns("ChemicalPlaceDetails"),
                Is.SupersetOf(new[] { "PropertyLocationId", "Description", "PhotoFileName", "SortOrder" }));
            Assert.That(Columns("ChemicalPlaceDetailVersions"), Does.Contain("ChemicalPlaceDetailId"));
        });
    }

    [TestCase("ChemicalPlacements")]
    [TestCase("ChemicalPlaceDetails")]
    public void Migration_PropertyLocationId_HasRestrictFk(string table)
    {
        MigrateTo(_migrationUnderTest);

        var rules = Strings(
            "SELECT rc.DELETE_RULE FROM information_schema.REFERENTIAL_CONSTRAINTS rc " +
            "JOIN information_schema.KEY_COLUMN_USAGE k ON k.CONSTRAINT_SCHEMA = rc.CONSTRAINT_SCHEMA " +
            "AND k.CONSTRAINT_NAME = rc.CONSTRAINT_NAME AND k.TABLE_NAME = rc.TABLE_NAME " +
            "WHERE rc.CONSTRAINT_SCHEMA = DATABASE() AND rc.TABLE_NAME = '" + table + "' " +
            "AND rc.REFERENCED_TABLE_NAME = 'PropertyLocations' AND k.COLUMN_NAME = 'PropertyLocationId'");

        Assert.That(rules, Is.EqualTo(new[] { "RESTRICT" }));
    }

    [Test]
    public void Migration_Placements_ReKeyedOnPropertyLocationId()
    {
        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            Assert.That(Columns("ChemicalPlacements"), Does.Contain("PropertyLocationId").And.No.Contain("LocationId"));
            Assert.That(Columns("ChemicalPlacementVersions"),
                Does.Contain("PropertyLocationId").And.No.Contain("LocationId"));
            Assert.That(Strings(
                    "SELECT CONCAT_WS('|', NON_UNIQUE, SEQ_IN_INDEX, COLUMN_NAME) FROM information_schema.STATISTICS " +
                    "WHERE table_schema = DATABASE() AND table_name = 'ChemicalPlacements' " +
                    "AND index_name = 'IX_ChemicalPlacements_PropertyLocationId_RemovedAt' ORDER BY SEQ_IN_INDEX"),
                Is.EqualTo(new[] { "1|1|PropertyLocationId", "1|2|RemovedAt" }));
        });
    }

    [Test]
    public void Migration_PlaceDetails_OneRowPerArea_RemovedRowsIncluded()
    {
        MigrateTo(_migrationUnderTest);
        WithRawSession(() =>
        {
            _dbContext.Database.ExecuteSqlRaw("INSERT INTO `PropertyLocations` (`Id`, `PropertyId`, `Kind`, `Name`) " +
                                              "VALUES (901, 1, 2, 'Kemirum'), (902, 1, 2, 'Lade')");
            _dbContext.Database.ExecuteSqlRaw("INSERT INTO `ChemicalPlaceDetails` (`PropertyLocationId`, `WorkflowState`) " +
                                              "VALUES (901, 'removed'), (902, 'created')");
            Assert.That(() => _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `ChemicalPlaceDetails` (`PropertyLocationId`, `WorkflowState`) VALUES (901, 'created')"),
                Throws.Exception.Message.Contains("Duplicate"));
        });
    }

    [Test]
    public void Migration_OtherTables_SchemaUnchanged()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.That(before.Where(r => !IsChangedByKemi(r)), Is.EquivalentTo(after.Where(r => !IsChangedByKemi(r))));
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

    // As SharedAreasHalebidMigrationUTest: one connection, FK checks off so the rows need no parents, and a relaxed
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
