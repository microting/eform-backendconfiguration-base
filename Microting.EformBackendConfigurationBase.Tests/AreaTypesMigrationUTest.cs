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
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using NUnit.Framework;

// The raw SQL below concatenates only literals, table names, and the session sql_mode read back from the server.
#pragma warning disable EF1002, EF1003

// AreaTypes: four new tables and one nullable AreaTypeId (with its index and foreign key) on PropertyLocations and
// PropertyLocationVersions, right after SharedAreasHalebid. Every existing table, column, index, foreign key and
// row stays as it was. The fixture starts before AreaTypes and moves to it.
[TestFixture]
public class AreaTypesMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "bc-area-types-migration-tests";

    protected override string MigrationName => "AreaTypes";

    private const string PreviousMigrationName = "SharedAreasHalebid";

    private static readonly string[] NewTables =
    {
        "AreaTypes", "AreaTypeVersions", "AreaTypeModules", "AreaTypeModuleVersions"
    };

    private static readonly string[] TablesWithRows = { "PropertyLocations", "PropertyLocationVersions" };

    private static bool IsNewTable(string row) =>
        NewTables.Any(t => row.StartsWith(t + "|", StringComparison.Ordinal));

    // The new column on the two existing tables, its index and its foreign key.
    private static bool IsAddedToExistingTable(string row) =>
        row.StartsWith("PropertyLocations|col|AreaTypeId|", StringComparison.Ordinal) ||
        row.StartsWith("PropertyLocationVersions|col|AreaTypeId|", StringComparison.Ordinal) ||
        row.StartsWith("PropertyLocations|idx|IX_PropertyLocations_AreaTypeId|", StringComparison.Ordinal) ||
        row.StartsWith("PropertyLocations|fk|FK_PropertyLocations_AreaTypes_AreaTypeId|", StringComparison.Ordinal);

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_IsRightAfterSharedAreasHalebid()
    {
        Assert.That(_previousMigration, Does.EndWith("_" + PreviousMigrationName));
    }

    [Test]
    public void Migration_OnDatabaseWithExistingRows_KeepsThem()
    {
        InsertExistingRows();
        var before = TablesWithRows.ToDictionary(t => t, Dump);
        Assert.That(before.Values.Select(rows => rows.Count), Is.All.EqualTo(1));

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var table in TablesWithRows)
            {
                var after = Dump(table);
                Assert.That(after, Has.Count.EqualTo(1), table);
                Assert.That(after[0], Is.EqualTo(before[table][0] + "|<null>"), table + ": same row, AreaTypeId NULL");
            }
        });
    }

    [Test]
    public void Migrations_Up_HaveOnlyCreateTableCreateIndexAddColumnAddForeignKey()
    {
        var assembly = _dbContext.GetService<IMigrationsAssembly>();
        var migration = assembly.CreateMigration(assembly.Migrations[_migrationUnderTest], _dbContext.Database.ProviderName);

        var operations = migration.UpOperations;

        Assert.That(operations, Is.Not.Empty);
        Assert.That(operations.Where(o => o is not CreateTableOperation and not CreateIndexOperation
                and not AddColumnOperation and not AddForeignKeyOperation)
            .Select(o => o.GetType().Name), Is.Empty);
        Assert.That(operations.OfType<CreateTableOperation>().Select(o => o.Name), Is.EquivalentTo(NewTables));
        var columns = operations.OfType<AddColumnOperation>().ToList();
        Assert.That(columns.Select(c => c.Table), Is.EquivalentTo(new[] { "PropertyLocations", "PropertyLocationVersions" }));
        Assert.That(columns, Has.All.Matches<AddColumnOperation>(c =>
            c.Name == "AreaTypeId" && c.ClrType == typeof(int) && c.IsNullable));
        Assert.That(operations.OfType<AddForeignKeyOperation>().Select(o => o.Table),
            Is.EqualTo(new[] { "PropertyLocations" }));
        Assert.That(operations.OfType<CreateIndexOperation>().Select(o => o.Table).Distinct(),
            Is.SubsetOf(NewTables.Concat(new[] { "PropertyLocations" })));
    }

    [Test]
    public void Migration_LeavesExistingTablesUnchanged()
    {
        var before = SchemaFingerprint();
        Assert.That(before.Where(IsNewTable), Is.Empty, "the new tables do not exist before the migration");

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows of existing tables that changed or disappeared");
            Assert.That(after.Except(before).Where(row => !IsNewTable(row) && !IsAddedToExistingTable(row)),
                Is.Empty, "rows added to existing tables other than the AreaTypeId column, its index and its foreign key");
            Assert.That(after.Where(IsAddedToExistingTable).Count(), Is.EqualTo(4));
            Assert.That(after.Where(IsNewTable).Select(row => row.Split('|')[0]).Distinct(),
                Is.EquivalentTo(NewTables));
        });
    }

    [Test]
    public void NewTables_HaveTheKeysAndColumnTypesOfTheSpec()
    {
        MigrateTo(_migrationUnderTest);

        var rows = SchemaFingerprint();

        Assert.Multiple(() =>
        {
            Assert.That(rows, Has.Some.StartsWith("AreaTypes|col|Name|varchar(250)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypes|col|NameKey|varchar(250)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypes|col|Color|varchar(7)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypes|col|ClosedAt|datetime(6)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypes|col|ClosedByUserId|int(11)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypes|col|LiveNameKey|varchar(250)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypes|idx|IX_AreaTypes_LiveNameKey|0|1|LiveNameKey"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypeModules|idx|IX_AreaTypeModules_AreaTypeId_Module|0|1|AreaTypeId"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypeModules|idx|IX_AreaTypeModules_AreaTypeId_Module|0|2|Module"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypeModules|fk|FK_AreaTypeModules_AreaTypes_AreaTypeId|AreaTypes|RESTRICT"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypeVersions|col|AreaTypeId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypeModuleVersions|col|AreaTypeModuleId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("AreaTypeModuleVersions|col|AreaTypeId|int(11)|NO|"));
            Assert.That(rows, Has.Some.StartsWith("PropertyLocations|col|AreaTypeId|int(11)|YES|"));
            Assert.That(rows, Has.Some.StartsWith("PropertyLocationVersions|col|AreaTypeId|int(11)|YES|"));
            Assert.That(rows.Where(r => r.StartsWith("AreaTypeVersions|fk|") || r.StartsWith("AreaTypeModuleVersions|fk|")),
                Is.Empty, "the version tables have no foreign keys");
        });
    }

    [Test]
    public void PropertyLocation_AreaTypeId_HasRestrictFk()
    {
        MigrateTo(_migrationUnderTest);

        var rule = Scalar(
            "SELECT DELETE_RULE FROM information_schema.REFERENTIAL_CONSTRAINTS WHERE constraint_schema = DATABASE() " +
            "AND TABLE_NAME = 'PropertyLocations' AND CONSTRAINT_NAME = 'FK_PropertyLocations_AreaTypes_AreaTypeId'");

        Assert.That(rule, Is.EqualTo("RESTRICT"));
    }

    [Test]
    public void Down_RemovesTheNewTablesAndColumns_AndNothingElse()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);
        var migrated = SchemaFingerprint();

        MigrateTo(_previousMigration);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));

        MigrateTo(_migrationUnderTest);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(migrated));
    }

    // Every column of every row, in column order, as text: a changed value or a lost row shows. After the migration
    // the AreaTypeId column is last, so its NULL is appended by the caller's expectation.
    private List<string> Dump(string table)
    {
        var columns = Strings(
            "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + table + "' ORDER BY ORDINAL_POSITION");
        var row = string.Join(", ", columns.Select(c => "COALESCE(CAST(`" + c + "` AS CHAR), '<null>')"));
        return Strings("SELECT CONCAT_WS('|', " + row + ") FROM `" + table + "` ORDER BY `Id`");
    }

    // One connection, FK checks off so the rows need no parents, and a relaxed sql_mode so omitted NOT NULL columns
    // take implicit defaults. Both settings are put back afterwards.
    private void InsertExistingRows()
    {
        _dbContext.Database.OpenConnection();
        try
        {
            var previousSqlMode = (string)Scalar("SELECT @@SESSION.sql_mode");
            try
            {
                _dbContext.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 0");
                _dbContext.Database.ExecuteSqlRaw("SET SESSION sql_mode = ''");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `PropertyLocations` (`Id`, `PropertyId`, `Kind`, `Name`, `SortOrder`, `QrCode`, " +
                    "`CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
                    "VALUES (1, 1, 1, 'Stald 1', 1, 'QR1', '2026-03-01 06:00:00', '2026-03-01 06:00:00', 'created', 1, 1, 1)");
                _dbContext.Database.ExecuteSqlRaw(
                    "INSERT INTO `PropertyLocationVersions` (`Id`, `PropertyLocationId`, `PropertyId`, `Kind`, `Name`, " +
                    "`SortOrder`, `QrCode`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, " +
                    "`UpdatedByUserId`, `Version`) VALUES (1, 1, 1, 1, 'Stald 1', 1, 'QR1', '2026-03-01 06:00:00', " +
                    "'2026-03-01 06:00:00', 'created', 1, 1, 1)");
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
