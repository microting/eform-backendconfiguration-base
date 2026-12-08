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
using MySqlConnector;
using NUnit.Framework;

// The raw SQL below concatenates only literals, table names and migration ids.
#pragma warning disable EF1002, EF1003

// AddAdhocM6Schema (spec §4): Status with its backfill, the new AdhocTasks/comment/photo columns and
// seven new tables, additive and guarded (re-runnable).
[TestFixture]
public class AdhocM6SchemaMigrationUTest : MigrationTestBase
{
    protected override string DatabaseName => "backend-configuration-pn-adhoc-m6-migration-tests";

    protected override string MigrationName => "AddAdhocM6Schema";

    private static readonly string[] NewTables =
    {
        "AdhocFolders", "AdhocFolderVersions", "AdhocTaskGroupAssignments", "AdhocTaskGroupAssignmentVersions",
        "AdhocTaskEvents", "AdhocTaskSeen", "AdhocRules", "AdhocRuleVersions", "AdhocRuleGroups",
        "AdhocRuleGroupVersions", "AdhocNotifications"
    };

    private static readonly string[] TaskColumns =
    {
        "Status", "FolderId", "Source", "SourceRef", "CreatedByKind", "CreatedByEformUserId", "CreatedByName",
        "DeadlineDate", "DeadlineTimeMinutes", "EditVersion", "ClientRequestId", "CompletedByKind",
        "CompletedByUserId", "CompletedByName", "PurgeAfter"
    };

    private static readonly string[] CommentColumns = { "AuthorKind", "AuthorUserId", "AuthorName", "ClientRequestId" };

    private static readonly string[] PhotoColumns = { "UploadedByWorkerId", "UploadedByUserId" };

    private static readonly Dictionary<string, string[]> NewColumns = new()
    {
        ["AdhocTasks"] = TaskColumns,
        ["AdhocTaskVersions"] = TaskColumns,
        ["AdhocTaskComments"] = CommentColumns,
        ["AdhocTaskCommentVersions"] = CommentColumns,
        ["AdhocTaskPhotos"] = PhotoColumns,
        ["AdhocTaskPhotoVersions"] = PhotoColumns
    };

    // Per table: "index|U or N|columns in order". Exactly these, nothing more.
    private static readonly Dictionary<string, string[]> ExpectedIndexes = new()
    {
        ["AdhocTasks"] = new[]
        {
            "PRIMARY|U|Id", "IX_AdhocTasks_AreaId|N|AreaId", "IX_AdhocTasks_PropertyId|N|PropertyId",
            "IX_AdhocTasks_UpdatedAt|N|UpdatedAt", "IX_AdhocTasks_Status_PropertyId|N|Status,PropertyId",
            "IX_AdhocTasks_FolderId|N|FolderId",
            "IX_AdhocTasks_CreatedByWorkerId_ClientRequestId|U|CreatedByWorkerId,ClientRequestId"
        },
        ["AdhocTaskComments"] = new[]
        {
            "PRIMARY|U|Id", "IX_AdhocTaskComments_AdhocTaskId|N|AdhocTaskId",
            "IX_AdhocTaskComments_AdhocTaskId_AuthorWorkerId_ClientRequestId|U|AdhocTaskId,AuthorWorkerId,ClientRequestId"
        },
        ["AdhocFolders"] = new[] { "PRIMARY|U|Id", "IX_AdhocFolders_ParentId_SortOrder|N|ParentId,SortOrder" },
        ["AdhocFolderVersions"] = new[] { "PRIMARY|U|Id" },
        ["AdhocTaskGroupAssignments"] = new[]
        {
            "PRIMARY|U|Id", "IX_AdhocTaskGroupAssignments_AdhocTaskId|N|AdhocTaskId",
            "IX_AdhocTaskGroupAssignments_WorkerTagId|N|WorkerTagId"
        },
        ["AdhocTaskGroupAssignmentVersions"] = new[] { "PRIMARY|U|Id" },
        ["AdhocTaskEvents"] = new[]
        {
            "PRIMARY|U|Id", "IX_AdhocTaskEvents_AdhocTaskId_ClientRequestId|U|AdhocTaskId,ClientRequestId",
            "IX_AdhocTaskEvents_AdhocTaskId_OccurredAt|N|AdhocTaskId,OccurredAt"
        },
        ["AdhocTaskSeen"] = new[] { "PRIMARY|U|Id", "IX_AdhocTaskSeen_AdhocTaskId_SiteId|U|AdhocTaskId,SiteId" },
        ["AdhocRules"] = new[] { "PRIMARY|U|Id", "IX_AdhocRules_Key|U|Key" },
        ["AdhocRuleVersions"] = new[] { "PRIMARY|U|Id" },
        ["AdhocRuleGroups"] = new[] { "PRIMARY|U|Id", "IX_AdhocRuleGroups_AdhocRuleId_WorkerTagId|U|AdhocRuleId,WorkerTagId" },
        ["AdhocRuleGroupVersions"] = new[] { "PRIMARY|U|Id" },
        ["AdhocNotifications"] = new[]
        {
            "PRIMARY|U|Id", "IX_AdhocNotifications_DedupeKey|U|DedupeKey",
            "IX_AdhocNotifications_Status_NextAttemptAt|N|Status,NextAttemptAt"
        }
    };

    // Every FK this migration adds: "table|constraint|referenced table|delete rule".
    private static readonly string[] ExpectedForeignKeys =
    {
        "AdhocFolders|FK_AdhocFolders_AdhocFolders_ParentId|AdhocFolders|RESTRICT",
        "AdhocRuleGroups|FK_AdhocRuleGroups_AdhocRules_AdhocRuleId|AdhocRules|CASCADE",
        "AdhocTaskEvents|FK_AdhocTaskEvents_AdhocTasks_AdhocTaskId|AdhocTasks|CASCADE",
        "AdhocTaskGroupAssignments|FK_AdhocTaskGroupAssignments_AdhocTasks_AdhocTaskId|AdhocTasks|CASCADE",
        // Added with foreign_key_checks = 0 (INPLACE, see the migration): MariaDB 10.8 then records ON DELETE
        // RESTRICT as NO ACTION, which InnoDB enforces identically (checked immediately, delete refused).
        "AdhocTasks|FK_AdhocTasks_AdhocFolders_FolderId|AdhocFolders|NO ACTION",
        "AdhocTaskSeen|FK_AdhocTaskSeen_AdhocTasks_AdhocTaskId|AdhocTasks|CASCADE"
    };

    // The fixture database keeps its rows between tests (Setup only moves the schema back), so each
    // test starts from empty task tables, with ids from 1.
    [SetUp]
    public void ClearTaskRows()
    {
        foreach (var table in new[]
                 {
                     "AdhocTaskCommentVersions", "AdhocTaskComments", "AdhocTaskPhotoVersions", "AdhocTaskPhotos",
                     "AdhocTaskVersions", "AdhocTasks", "Properties"
                 })
        {
            _dbContext.Database.ExecuteSqlRaw(
                "SET FOREIGN_KEY_CHECKS = 0; TRUNCATE TABLE `" + table + "`; SET FOREIGN_KEY_CHECKS = 1;");
        }
    }

    [Test]
    public void Model_HasNoChangesMissingFromTheSnapshot()
    {
        Assert.That(_dbContext.Database.HasPendingModelChanges(), Is.False);
    }

    [Test]
    public void Migration_OnEmptyDatabase_CreatesEverything()
    {
        _dbContext.Database.EnsureDeleted();

        MigrateTo(_migrationUnderTest);

        AssertMigrated();
    }

    [Test]
    public void Migration_FromPreviousMigration_OnlyAdds()
    {
        var before = SchemaFingerprint();

        MigrateTo(_migrationUnderTest);
        var after = SchemaFingerprint();

        AssertMigrated();
        var outsideNewTables = after.Except(before)
            .Where(row => !NewTables.Contains(row.Split('|')[0]))
            .ToList();
        var allowed = new HashSet<string>(
            NewColumns.SelectMany(t => t.Value.Select(c => t.Key + "|col|" + c)).Concat(new[]
            {
                "AdhocTasks|idx|IX_AdhocTasks_UpdatedAt",
                "AdhocTasks|idx|IX_AdhocTasks_Status_PropertyId",
                "AdhocTasks|idx|IX_AdhocTasks_FolderId",
                "AdhocTasks|idx|IX_AdhocTasks_CreatedByWorkerId_ClientRequestId",
                "AdhocTaskComments|idx|IX_AdhocTaskComments_AdhocTaskId_AuthorWorkerId_ClientRequestId",
                "AdhocTasks|fk|FK_AdhocTasks_AdhocFolders_FolderId"
            }));

        Assert.Multiple(() =>
        {
            Assert.That(before.Except(after), Is.Empty, "schema rows that changed or disappeared");
            Assert.That(outsideNewTables.Where(row => !allowed.Contains(string.Join('|', row.Split('|').Take(3)))),
                Is.Empty, "outside the new tables, only the listed columns, indexes and FK are added");
            Assert.That(outsideNewTables.Count(r => r.Contains("|col|", StringComparison.Ordinal)),
                Is.EqualTo(NewColumns.Sum(t => t.Value.Length)), "every new column is added");
        });
    }

    [Test]
    public void Migration_BackfillsStatus_FromEveryBooleanCombination()
    {
        InsertProperty();
        foreach (var (completed, archived) in new[] { (0, 0), (1, 0), (0, 1), (1, 1) })
        {
            InsertOldTask(completed, archived);
        }

        MigrateTo(_migrationUnderTest);

        Assert.Multiple(() =>
        {
            foreach (var table in new[] { "AdhocTasks", "AdhocTaskVersions" })
            {
                Assert.That(Strings("SELECT CAST(`Status` AS CHAR) FROM `" + table + "` ORDER BY `Id`"),
                    Is.EqualTo(new[] { "2", "4", "5", "5" }), table);
            }
        });
    }

    [Test]
    public void Migration_LeavesNewNullableColumnsNull_AndDefaultsZero()
    {
        InsertProperty();
        InsertOldTask(0, 0);
        InsertOldTask(1, 1);

        MigrateTo(_migrationUnderTest);

        var nullable = new[]
        {
            "FolderId", "SourceRef", "CreatedByEformUserId", "CreatedByName", "DeadlineDate", "DeadlineTimeMinutes",
            "ClientRequestId", "CompletedByUserId", "CompletedByName", "PurgeAfter"
        };
        Assert.Multiple(() =>
        {
            foreach (var table in new[] { "AdhocTasks", "AdhocTaskVersions" })
            {
                foreach (var column in nullable)
                {
                    Assert.That(Scalar("SELECT COUNT(*) FROM `" + table + "` WHERE `" + column + "` IS NOT NULL"),
                        Is.EqualTo(0L), table + "." + column);
                }

                foreach (var column in new[] { "Source", "CreatedByKind", "EditVersion", "CompletedByKind" })
                {
                    Assert.That(Strings("SELECT CAST(`" + column + "` AS CHAR) FROM `" + table + "` ORDER BY `Id`"),
                        Is.EqualTo(new[] { "0", "0" }), table + "." + column);
                }

                Assert.That(Strings("SELECT DATE_FORMAT(`Deadline`, '%Y-%m-%d %H:%i:%s') FROM `" + table + "` ORDER BY `Id`"),
                    Is.EqualTo(new[] { "2026-12-08 23:00:00", "2026-12-08 23:00:00" }), table + ".Deadline unchanged");
            }
        });
    }

    // Older plugin/service builds keep running against the migrated schema until they are bumped.
    [Test]
    public void Migration_OldBuildInsertsStillWork_AndGetStatusNew()
    {
        MigrateTo(_migrationUnderTest);

        InsertProperty();
        Assert.That(() =>
        {
            InsertOldTask(0, 0);
            InsertOldComment(1);
            InsertOldPhoto(1);
        }, Throws.Nothing);

        Assert.Multiple(() =>
        {
            Assert.That(Strings("SELECT CAST(`Status` AS CHAR) FROM `AdhocTasks`"), Is.EqualTo(new[] { "2" }));
            Assert.That(Strings("SELECT CAST(`Status` AS CHAR) FROM `AdhocTaskVersions`"), Is.EqualTo(new[] { "2" }));
            Assert.That(Strings("SELECT CAST(`AuthorKind` AS CHAR) FROM `AdhocTaskComments`"), Is.EqualTo(new[] { "0" }));
            Assert.That(Scalar("SELECT COUNT(*) FROM `AdhocTaskCommentVersions`"), Is.EqualTo(1L));
            Assert.That(Scalar("SELECT COUNT(*) FROM `AdhocTaskPhotos` WHERE `UploadedByWorkerId` IS NULL"), Is.EqualTo(1L));
            Assert.That(Scalar("SELECT COUNT(*) FROM `AdhocTaskPhotoVersions`"), Is.EqualTo(1L));
        });
    }

    [Test]
    public void UniqueIndexes_AcceptManyNulls_RejectDuplicates()
    {
        MigrateTo(_migrationUnderTest);
        InsertProperty();

        // Tasks: (CreatedByWorkerId, ClientRequestId).
        Assert.That(() =>
        {
            InsertTask(7, null);
            InsertTask(7, null);
            InsertTask(7, "req-1");
        }, Throws.Nothing);
        Assert.That(() => InsertTask(7, "req-1"), ThrowsDuplicate());

        // Comments: (AdhocTaskId, AuthorWorkerId, ClientRequestId).
        Assert.That(() =>
        {
            InsertComment(1, null);
            InsertComment(1, null);
            InsertComment(1, "req-1");
        }, Throws.Nothing);
        Assert.That(() => InsertComment(1, "req-1"), ThrowsDuplicate());

        // Events: (AdhocTaskId, ClientRequestId).
        Assert.That(() =>
        {
            InsertEvent(1, null);
            InsertEvent(1, null);
            InsertEvent(1, "req-1");
        }, Throws.Nothing);
        Assert.That(() => InsertEvent(1, "req-1"), ThrowsDuplicate());
    }

    [Test]
    public void Migration_RerunAfterPartialApplication_IsANoOp()
    {
        InsertProperty();
        InsertOldTask(1, 0);
        MigrateTo(_migrationUnderTest);
        // Written by newer code after the first run: must survive the re-run (D5 guard).
        _dbContext.Database.ExecuteSqlRaw("UPDATE `AdhocTasks` SET `Status` = 3");

        // A pod that died part-way, before EF recorded the migration.
        _dbContext.Database.ExecuteSqlRaw("DROP TABLE `AdhocNotifications`");
        _dbContext.Database.ExecuteSqlRaw("ALTER TABLE `AdhocTaskPhotoVersions` DROP COLUMN `UploadedByUserId`");
        _dbContext.Database.ExecuteSqlRaw("ALTER TABLE `AdhocTasks` DROP FOREIGN KEY `FK_AdhocTasks_AdhocFolders_FolderId`");
        _dbContext.Database.ExecuteSqlRaw(
            "DELETE FROM `__EFMigrationsHistory` WHERE `MigrationId` = '" + _migrationUnderTest + "'");

        Assert.That(() => MigrateTo(_migrationUnderTest), Throws.Nothing);
        AssertMigrated();
        Assert.That(Strings("SELECT CAST(`Status` AS CHAR) FROM `AdhocTasks`"), Is.EqualTo(new[] { "3" }));
    }

    [Test]
    public void Migration_RunTwiceFromTheTop_IsANoOp()
    {
        MigrateTo(_migrationUnderTest);
        _dbContext.Database.ExecuteSqlRaw(
            "DELETE FROM `__EFMigrationsHistory` WHERE `MigrationId` = '" + _migrationUnderTest + "'");
        var before = SchemaFingerprint();

        Assert.That(() => MigrateTo(_migrationUnderTest), Throws.Nothing);
        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));
    }

    [Test]
    public void Down_RemovesEverything_AndNothingElse()
    {
        var before = SchemaFingerprint();
        MigrateTo(_migrationUnderTest);

        MigrateTo(_previousMigration);

        Assert.That(SchemaFingerprint(), Is.EquivalentTo(before));
    }

    // The SQL is hand-written (guarded), so pin that it creates what the model maps.
    [TestCase("AdhocTasks", "Status", "int(11)", "NO")]
    [TestCase("AdhocTasks", "DeadlineDate", "date", "YES")]
    [TestCase("AdhocTasks", "ClientRequestId", "varchar(64)", "YES")]
    [TestCase("AdhocTasks", "CreatedByName", "varchar(250)", "YES")]
    [TestCase("AdhocTasks", "PurgeAfter", "datetime(6)", "YES")]
    [TestCase("AdhocTaskVersions", "Status", "int(11)", "NO")]
    [TestCase("AdhocTaskVersions", "SourceRef", "longtext", "YES")]
    [TestCase("AdhocTaskComments", "AuthorName", "varchar(250)", "YES")]
    [TestCase("AdhocTaskCommentVersions", "ClientRequestId", "longtext", "YES")]
    [TestCase("AdhocTaskPhotos", "UploadedByWorkerId", "int(11)", "YES")]
    [TestCase("AdhocTaskEvents", "PayloadJson", "longtext", "YES")]
    [TestCase("AdhocTaskEvents", "Latitude", "double", "YES")]
    [TestCase("AdhocTaskEvents", "OccurredAt", "datetime(6)", "NO")]
    [TestCase("AdhocNotifications", "DedupeKey", "varchar(128)", "YES")]
    [TestCase("AdhocNotifications", "LastError", "varchar(500)", "YES")]
    [TestCase("AdhocNotifications", "PayloadJson", "longtext", "YES")]
    [TestCase("AdhocRules", "Key", "varchar(64)", "YES")]
    [TestCase("AdhocRules", "Enabled", "tinyint(1)", "NO")]
    [TestCase("AdhocFolders", "Name", "varchar(250)", "YES")]
    public void Migration_CreatesTheTypeTheModelMaps(string table, string column, string expectedType, string expectedNullable)
    {
        MigrateTo(_migrationUnderTest);

        var where = "WHERE table_schema = DATABASE() AND table_name = '" + table + "' AND column_name = '" + column + "'";
        Assert.That(Scalar("SELECT COLUMN_TYPE FROM information_schema.COLUMNS " + where), Is.EqualTo(expectedType));
        Assert.That(Scalar("SELECT IS_NULLABLE FROM information_schema.COLUMNS " + where), Is.EqualTo(expectedNullable));
    }

    // Database defaults live only in the SQL (old builds that do not name the column still insert).
    [TestCase("AdhocTasks", "Status", "2")]
    [TestCase("AdhocTaskVersions", "Status", "2")]
    [TestCase("AdhocTasks", "Source", "0")]
    [TestCase("AdhocTasks", "CreatedByKind", "0")]
    [TestCase("AdhocTasks", "EditVersion", "0")]
    [TestCase("AdhocTasks", "CompletedByKind", "0")]
    [TestCase("AdhocTaskVersions", "CompletedByKind", "0")]
    [TestCase("AdhocTaskComments", "AuthorKind", "0")]
    [TestCase("AdhocTaskCommentVersions", "AuthorKind", "0")]
    public void Migration_GivesTheIntColumnsTheirDefault(string table, string column, string expectedDefault)
    {
        MigrateTo(_migrationUnderTest);

        Assert.That(Scalar(
            "SELECT COLUMN_DEFAULT FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
            "AND table_name = '" + table + "' AND column_name = '" + column + "'"), Is.EqualTo(expectedDefault));
    }

    [TestCase("AdhocFolders")]
    [TestCase("AdhocFolderVersions")]
    [TestCase("AdhocTaskGroupAssignments")]
    [TestCase("AdhocTaskGroupAssignmentVersions")]
    [TestCase("AdhocTaskEvents")]
    [TestCase("AdhocTaskSeen")]
    [TestCase("AdhocRules")]
    [TestCase("AdhocRuleVersions")]
    [TestCase("AdhocRuleGroups")]
    [TestCase("AdhocRuleGroupVersions")]
    [TestCase("AdhocNotifications")]
    [TestCase("AdhocTasks")]
    [TestCase("AdhocTaskVersions")]
    [TestCase("AdhocTaskComments")]
    [TestCase("AdhocTaskCommentVersions")]
    [TestCase("AdhocTaskPhotos")]
    [TestCase("AdhocTaskPhotoVersions")]
    public void Migration_CreatesExactlyTheMappedColumns(string table)
    {
        MigrateTo(_migrationUnderTest);

        Assert.That(DatabaseColumns(table), Is.EqualTo(MappedColumns(table)));
    }

    private void AssertMigrated()
    {
        Assert.Multiple(() =>
        {
            foreach (var table in NewTables.Concat(NewColumns.Keys))
            {
                Assert.That(DatabaseColumns(table), Is.EqualTo(MappedColumns(table)), table + " columns");
            }

            foreach (var (table, indexes) in ExpectedIndexes)
            {
                Assert.That(Strings(
                        "SELECT CONCAT(INDEX_NAME, '|', IF(MAX(NON_UNIQUE) = 0, 'U', 'N'), '|', " +
                        "GROUP_CONCAT(COLUMN_NAME ORDER BY SEQ_IN_INDEX SEPARATOR ',')) " +
                        "FROM information_schema.STATISTICS WHERE table_schema = DATABASE() AND table_name = '" + table +
                        "' GROUP BY INDEX_NAME"),
                    Is.EquivalentTo(indexes), table + " indexes");
            }

            Assert.That(Strings(
                    "SELECT CONCAT_WS('|', TABLE_NAME, CONSTRAINT_NAME, REFERENCED_TABLE_NAME, DELETE_RULE) " +
                    "FROM information_schema.REFERENTIAL_CONSTRAINTS WHERE constraint_schema = DATABASE() " +
                    "AND (TABLE_NAME IN ('" + string.Join("','", NewTables) + "') " +
                    "OR CONSTRAINT_NAME = 'FK_AdhocTasks_AdhocFolders_FolderId')"),
                Is.EquivalentTo(ExpectedForeignKeys), "foreign keys");
        });
    }

    private List<string> DatabaseColumns(string table) => Strings(
        "SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE table_schema = DATABASE() " +
        "AND table_name = '" + table + "' ORDER BY COLUMN_NAME");

    private List<string> MappedColumns(string table) => _dbContext.Model.GetEntityTypes()
        .Single(e => e.GetTableName() == table)
        .GetProperties().Select(p => p.GetColumnName())
        .OrderBy(c => c, StringComparer.OrdinalIgnoreCase).ToList();

    private static NUnit.Framework.Constraints.IResolveConstraint ThrowsDuplicate() =>
        Throws.InstanceOf<MySqlException>().With.Message.Contains("Duplicate entry");

    private void InsertProperty() => _dbContext.Database.ExecuteSqlRaw(
        "INSERT INTO `Properties` (`Id`, `Name`, `ItemPlanningTagId`, `ComplianceStatus`, `ComplianceStatusThirty`, " +
        "`WorkorderEnable`, `IsFarm`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, " +
        "`Version`) VALUES (1, 'Example Farm', 0, 0, 0, 0, 1, UTC_TIMESTAMP(), UTC_TIMESTAMP(), 'created', 1, 1, 1)");

    // The INSERTs an older build issues: every column the model had before this migration.
    private void InsertOldTask(int completed, int archived)
    {
        const string columns =
            "`Title`, `Description`, `Urgent`, `PropertyId`, `Deadline`, `VisibleReminder`, `DeadlineReminder`, " +
            "`DeadlineReminderRepeat`, `VisibleReminderTimeMinutes`, `DeadlineReminderTimeMinutes`, `ExecutionRule`, " +
            "`CreatedByWorkerId`, `Completed`, `Archived`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, " +
            "`CreatedByUserId`, `UpdatedByUserId`, `Version`";
        var values =
            "'Fix the gate', 'text', 0, 1, '2026-12-08 23:00:00', 0, 0, 0, 480, 480, 0, 7, " + completed + ", " + archived +
            ", NOW(6), NOW(6), 'created', 0, 0, 1";
        _dbContext.Database.ExecuteSqlRaw("INSERT INTO `AdhocTasks` (" + columns + ") VALUES (" + values + ")");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AdhocTaskVersions` (`AdhocTaskEntityId`, " + columns + ") VALUES (LAST_INSERT_ID(), " + values + ")");
    }

    private void InsertOldComment(int taskId)
    {
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AdhocTaskComments` (`AdhocTaskId`, `AuthorWorkerId`, `Text`, `CreatedAt`, `UpdatedAt`, " +
            "`WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
            "VALUES (" + taskId + ", 7, 'Done soon', NOW(6), NOW(6), 'created', 0, 0, 1)");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AdhocTaskCommentVersions` (`AdhocTaskCommentId`, `AdhocTaskId`, `AuthorWorkerId`, `Text`, " +
            "`CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
            "VALUES (LAST_INSERT_ID(), " + taskId + ", 7, 'Done soon', NOW(6), NOW(6), 'created', 0, 0, 1)");
    }

    private void InsertOldPhoto(int taskId)
    {
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AdhocTaskPhotos` (`AdhocTaskId`, `UploadedDataId`, `ContentType`, `CreatedAt`, `UpdatedAt`, " +
            "`WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
            "VALUES (" + taskId + ", 42, 'image/jpeg', NOW(6), NOW(6), 'created', 0, 0, 1)");
        _dbContext.Database.ExecuteSqlRaw(
            "INSERT INTO `AdhocTaskPhotoVersions` (`AdhocTaskPhotoId`, `AdhocTaskId`, `UploadedDataId`, `ContentType`, " +
            "`CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) " +
            "VALUES (LAST_INSERT_ID(), " + taskId + ", 42, 'image/jpeg', NOW(6), NOW(6), 'created', 0, 0, 1)");
    }

    private static string Key(string clientRequestId) => clientRequestId == null ? "NULL" : "'" + clientRequestId + "'";

    private void InsertTask(int workerId, string clientRequestId) => _dbContext.Database.ExecuteSqlRaw(
        "INSERT INTO `AdhocTasks` (`Title`, `Urgent`, `PropertyId`, `VisibleReminder`, `DeadlineReminder`, " +
        "`DeadlineReminderRepeat`, `VisibleReminderTimeMinutes`, `DeadlineReminderTimeMinutes`, `ExecutionRule`, " +
        "`CreatedByWorkerId`, `Completed`, `Archived`, `ClientRequestId`, `CreatedAt`, `WorkflowState`, " +
        "`CreatedByUserId`, `UpdatedByUserId`, `Version`) VALUES ('Fix the gate', 0, 1, 0, 0, 0, 480, 480, 0, " +
        workerId + ", 0, 0, " + Key(clientRequestId) + ", NOW(6), 'created', 0, 0, 1)");

    private void InsertComment(int taskId, string clientRequestId) => _dbContext.Database.ExecuteSqlRaw(
        "INSERT INTO `AdhocTaskComments` (`AdhocTaskId`, `AuthorWorkerId`, `Text`, `ClientRequestId`, `CreatedAt`, " +
        "`WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) VALUES (" + taskId + ", 7, 'ok', " +
        Key(clientRequestId) + ", NOW(6), 'created', 0, 0, 1)");

    private void InsertEvent(int taskId, string clientRequestId) => _dbContext.Database.ExecuteSqlRaw(
        "INSERT INTO `AdhocTaskEvents` (`AdhocTaskId`, `Type`, `ActorKind`, `OccurredAt`, `Channel`, `ClientRequestId`, " +
        "`CreatedAt`, `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`) VALUES (" + taskId +
        ", 1, 0, NOW(6), 1, " + Key(clientRequestId) + ", NOW(6), 'created', 0, 0, 1)");
}
