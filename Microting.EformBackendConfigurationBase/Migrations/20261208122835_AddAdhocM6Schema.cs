using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddAdhocM6Schema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Adhoc M6 (spec §4). Additive only: seven new tables (four with Version tables), new
        // nullable or defaulted columns on AdhocTasks, AdhocTaskComments and AdhocTaskPhotos (and their
        // Versions), the Status backfill, five indexes and one FK.
        //
        // The SQL is what EF generates for the model, guarded: MariaDB DDL is not transactional (see
        // AddTaskNotifications), and both the plugin and the service run Migrate() against this
        // database, so a process that dies part-way re-runs Up from the top, and every statement must
        // then be a no-op. Each new table carries its PK, indexes and FKs in the one CREATE TABLE, so
        // it exists in full or not at all. Database defaults live only here, never in the EF model
        // (as DeviceToken.AppBadge): older builds that do not name the new columns keep inserting.

        // 1. New tables. Parents before children (AdhocFolders, AdhocRules before the tables that
        //    reference them).
        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocFolders` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Name` varchar(250) CHARACTER SET utf8mb4 NULL,
    `ParentId` int NULL,
    `SortOrder` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocFolders` PRIMARY KEY (`Id`),
    INDEX `IX_AdhocFolders_ParentId_SortOrder` (`ParentId`, `SortOrder`),
    CONSTRAINT `FK_AdhocFolders_AdhocFolders_ParentId` FOREIGN KEY (`ParentId`)
        REFERENCES `AdhocFolders` (`Id`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocFolderVersions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocFolderId` int NOT NULL,
    `Name` longtext CHARACTER SET utf8mb4 NULL,
    `ParentId` int NULL,
    `SortOrder` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocFolderVersions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocRules` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Key` varchar(64) CHARACTER SET utf8mb4 NULL,
    `Enabled` tinyint(1) NOT NULL,
    `AppliesToAll` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocRules` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_AdhocRules_Key` (`Key`)
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocRuleVersions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocRuleId` int NOT NULL,
    `Key` longtext CHARACTER SET utf8mb4 NULL,
    `Enabled` tinyint(1) NOT NULL,
    `AppliesToAll` tinyint(1) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocRuleVersions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocRuleGroups` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocRuleId` int NOT NULL,
    `WorkerTagId` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocRuleGroups` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_AdhocRuleGroups_AdhocRuleId_WorkerTagId` (`AdhocRuleId`, `WorkerTagId`),
    CONSTRAINT `FK_AdhocRuleGroups_AdhocRules_AdhocRuleId` FOREIGN KEY (`AdhocRuleId`)
        REFERENCES `AdhocRules` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocRuleGroupVersions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocRuleGroupId` int NOT NULL,
    `AdhocRuleId` int NOT NULL,
    `WorkerTagId` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocRuleGroupVersions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocTaskGroupAssignments` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocTaskId` int NOT NULL,
    `WorkerTagId` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocTaskGroupAssignments` PRIMARY KEY (`Id`),
    INDEX `IX_AdhocTaskGroupAssignments_AdhocTaskId` (`AdhocTaskId`),
    INDEX `IX_AdhocTaskGroupAssignments_WorkerTagId` (`WorkerTagId`),
    CONSTRAINT `FK_AdhocTaskGroupAssignments_AdhocTasks_AdhocTaskId` FOREIGN KEY (`AdhocTaskId`)
        REFERENCES `AdhocTasks` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocTaskGroupAssignmentVersions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocTaskGroupAssignmentId` int NOT NULL,
    `AdhocTaskId` int NOT NULL,
    `WorkerTagId` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocTaskGroupAssignmentVersions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocTaskEvents` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocTaskId` int NOT NULL,
    `Type` int NOT NULL,
    `ActorKind` int NOT NULL,
    `ActorSiteId` int NULL,
    `ActorUserId` int NULL,
    `ActorName` varchar(250) CHARACTER SET utf8mb4 NULL,
    `OccurredAt` datetime(6) NOT NULL,
    `Channel` int NOT NULL,
    `PayloadJson` longtext CHARACTER SET utf8mb4 NULL,
    `ClientRequestId` varchar(64) CHARACTER SET utf8mb4 NULL,
    `Latitude` double NULL,
    `Longitude` double NULL,
    `AccuracyMeters` double NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocTaskEvents` PRIMARY KEY (`Id`),
    INDEX `IX_AdhocTaskEvents_AdhocTaskId_OccurredAt` (`AdhocTaskId`, `OccurredAt`),
    UNIQUE INDEX `IX_AdhocTaskEvents_AdhocTaskId_ClientRequestId` (`AdhocTaskId`, `ClientRequestId`),
    CONSTRAINT `FK_AdhocTaskEvents_AdhocTasks_AdhocTaskId` FOREIGN KEY (`AdhocTaskId`)
        REFERENCES `AdhocTasks` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocTaskSeen` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `AdhocTaskId` int NOT NULL,
    `SiteId` int NOT NULL,
    `FirstSeenAt` datetime(6) NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocTaskSeen` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_AdhocTaskSeen_AdhocTaskId_SiteId` (`AdhocTaskId`, `SiteId`),
    CONSTRAINT `FK_AdhocTaskSeen_AdhocTasks_AdhocTaskId` FOREIGN KEY (`AdhocTaskId`)
        REFERENCES `AdhocTasks` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;");

        // AdhocTaskId deliberately has no FK (spec §4.4): an outbox row outlives a purged task.
        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `AdhocNotifications` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `Type` int NOT NULL,
    `AdhocTaskId` int NOT NULL,
    `RecipientSiteId` int NULL,
    `RecipientUserId` int NULL,
    `Channel` int NOT NULL,
    `PayloadJson` longtext CHARACTER SET utf8mb4 NULL,
    `Status` int NOT NULL,
    `Attempts` int NOT NULL,
    `NextAttemptAt` datetime(6) NOT NULL,
    `SentAt` datetime(6) NULL,
    `LastError` varchar(500) CHARACTER SET utf8mb4 NULL,
    `DedupeKey` varchar(128) CHARACTER SET utf8mb4 NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_AdhocNotifications` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_AdhocNotifications_DedupeKey` (`DedupeKey`),
    INDEX `IX_AdhocNotifications_Status_NextAttemptAt` (`Status`, `NextAttemptAt`)
) CHARACTER SET=utf8mb4;");

        // 2. New columns. Every int column is NOT NULL with a default (Status 2 = New, the rest 0), so
        //    existing rows need no UPDATE for them and an old build that inserts without them still
        //    works. The defaults are kept for good. Strings on the Version tables are longtext, as in
        //    every Version table.
        foreach (var (table, text64, text250) in new[]
                 {
                     ("AdhocTasks", "varchar(64)", "varchar(250)"),
                     ("AdhocTaskVersions", "longtext", "longtext")
                 })
        {
            migrationBuilder.Sql($@"
ALTER TABLE `{table}`
    ADD COLUMN IF NOT EXISTS `Status` int NOT NULL DEFAULT 2,
    ADD COLUMN IF NOT EXISTS `FolderId` int NULL,
    ADD COLUMN IF NOT EXISTS `Source` int NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS `SourceRef` {text64} CHARACTER SET utf8mb4 NULL,
    ADD COLUMN IF NOT EXISTS `CreatedByKind` int NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS `CreatedByEformUserId` int NULL,
    ADD COLUMN IF NOT EXISTS `CreatedByName` {text250} CHARACTER SET utf8mb4 NULL,
    ADD COLUMN IF NOT EXISTS `DeadlineDate` date NULL,
    ADD COLUMN IF NOT EXISTS `DeadlineTimeMinutes` int NULL,
    ADD COLUMN IF NOT EXISTS `EditVersion` int NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS `ClientRequestId` {text64} CHARACTER SET utf8mb4 NULL,
    ADD COLUMN IF NOT EXISTS `CompletedByKind` int NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS `CompletedByUserId` int NULL,
    ADD COLUMN IF NOT EXISTS `CompletedByName` {text250} CHARACTER SET utf8mb4 NULL,
    ADD COLUMN IF NOT EXISTS `PurgeAfter` datetime(6) NULL;");
        }

        foreach (var (table, text64, text250) in new[]
                 {
                     ("AdhocTaskComments", "varchar(64)", "varchar(250)"),
                     ("AdhocTaskCommentVersions", "longtext", "longtext")
                 })
        {
            migrationBuilder.Sql($@"
ALTER TABLE `{table}`
    ADD COLUMN IF NOT EXISTS `AuthorKind` int NOT NULL DEFAULT 0,
    ADD COLUMN IF NOT EXISTS `AuthorUserId` int NULL,
    ADD COLUMN IF NOT EXISTS `AuthorName` {text250} CHARACTER SET utf8mb4 NULL,
    ADD COLUMN IF NOT EXISTS `ClientRequestId` {text64} CHARACTER SET utf8mb4 NULL;");
        }

        foreach (var table in new[] { "AdhocTaskPhotos", "AdhocTaskPhotoVersions" })
        {
            migrationBuilder.Sql($@"
ALTER TABLE `{table}`
    ADD COLUMN IF NOT EXISTS `UploadedByWorkerId` int NULL,
    ADD COLUMN IF NOT EXISTS `UploadedByUserId` int NULL;");
        }

        // 3. Status backfill (spec §4.2): Archived -> 5, else Completed -> 4; open tasks keep the
        //    default 2. Only rows still at the default are touched, so a re-run never overwrites a
        //    status written by newer code. The same statement re-syncs rows that an older build marks
        //    completed/archived after this migration, before boolean sync ships (WS-H re-runs it).
        foreach (var table in new[] { "AdhocTasks", "AdhocTaskVersions" })
        {
            migrationBuilder.Sql($@"
UPDATE `{table}` SET `Status` = CASE WHEN `Archived` = 1 THEN 5 ELSE 4 END
WHERE `Status` = 2 AND (`Archived` = 1 OR `Completed` = 1);");
        }

        // 4. Indexes on the existing tables. The four AdhocTasks indexes are built in one ALTER, so the
        //    table is read once. Unique indexes allow many NULLs, so old clients that send no
        //    client_request_id still insert.
        migrationBuilder.Sql(@"
ALTER TABLE `AdhocTasks`
    ADD INDEX IF NOT EXISTS `IX_AdhocTasks_UpdatedAt` (`UpdatedAt`),
    ADD INDEX IF NOT EXISTS `IX_AdhocTasks_Status_PropertyId` (`Status`, `PropertyId`),
    ADD INDEX IF NOT EXISTS `IX_AdhocTasks_FolderId` (`FolderId`),
    ADD UNIQUE INDEX IF NOT EXISTS `IX_AdhocTasks_CreatedByWorkerId_ClientRequestId` (`CreatedByWorkerId`, `ClientRequestId`);");
        migrationBuilder.Sql(
            "CREATE UNIQUE INDEX IF NOT EXISTS `IX_AdhocTaskComments_AdhocTaskId_AuthorWorkerId_ClientRequestId` " +
            "ON `AdhocTaskComments` (`AdhocTaskId`, `AuthorWorkerId`, `ClientRequestId`);");

        // 5. FK last, after its index. No cascade: folders are soft-deleted. With foreign_key_checks on,
        //    InnoDB adds an FK by copying the table; off, it is INPLACE. Nothing is skipped: every
        //    FolderId is NULL here (the column is new, and no code writes it yet). One Sql() call, so
        //    the SETs run on the same session as the ALTER. On this path MariaDB 10.8 stores the rule as
        //    NO ACTION instead of RESTRICT; InnoDB enforces both the same way (the delete is refused).
        migrationBuilder.Sql(@"
SET SESSION foreign_key_checks = 0;
ALTER TABLE `AdhocTasks`
    ADD CONSTRAINT `FK_AdhocTasks_AdhocFolders_FolderId`
    FOREIGN KEY IF NOT EXISTS (`FolderId`) REFERENCES `AdhocFolders` (`Id`) ON DELETE RESTRICT;
SET SESSION foreign_key_checks = 1;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Lossy: status, folders, groups, events, seen, rules and notifications are dropped. Unlike Up,
        // Down is NOT re-runnable, on purpose (plain EF calls, as in AddArchiveFolders). Rollbacks are
        // attended and done once.
        migrationBuilder.DropForeignKey(
            name: "FK_AdhocTasks_AdhocFolders_FolderId",
            table: "AdhocTasks");

        migrationBuilder.DropTable(
            name: "AdhocFolders");

        migrationBuilder.DropTable(
            name: "AdhocFolderVersions");

        migrationBuilder.DropTable(
            name: "AdhocNotifications");

        migrationBuilder.DropTable(
            name: "AdhocRuleGroups");

        migrationBuilder.DropTable(
            name: "AdhocRuleGroupVersions");

        migrationBuilder.DropTable(
            name: "AdhocRuleVersions");

        migrationBuilder.DropTable(
            name: "AdhocTaskEvents");

        migrationBuilder.DropTable(
            name: "AdhocTaskGroupAssignments");

        migrationBuilder.DropTable(
            name: "AdhocTaskGroupAssignmentVersions");

        migrationBuilder.DropTable(
            name: "AdhocTaskSeen");

        migrationBuilder.DropTable(
            name: "AdhocRules");

        migrationBuilder.DropIndex(
            name: "IX_AdhocTasks_CreatedByWorkerId_ClientRequestId",
            table: "AdhocTasks");

        migrationBuilder.DropIndex(
            name: "IX_AdhocTasks_FolderId",
            table: "AdhocTasks");

        migrationBuilder.DropIndex(
            name: "IX_AdhocTasks_Status_PropertyId",
            table: "AdhocTasks");

        migrationBuilder.DropIndex(
            name: "IX_AdhocTasks_UpdatedAt",
            table: "AdhocTasks");

        migrationBuilder.DropIndex(
            name: "IX_AdhocTaskComments_AdhocTaskId_AuthorWorkerId_ClientRequestId",
            table: "AdhocTaskComments");

        migrationBuilder.DropColumn(
            name: "ClientRequestId",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "CompletedByKind",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "CompletedByName",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "CompletedByUserId",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "CreatedByEformUserId",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "CreatedByKind",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "CreatedByName",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "DeadlineDate",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "DeadlineTimeMinutes",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "EditVersion",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "FolderId",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "PurgeAfter",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "Source",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "SourceRef",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "AdhocTaskVersions");

        migrationBuilder.DropColumn(
            name: "ClientRequestId",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "CompletedByKind",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "CompletedByName",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "CompletedByUserId",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "CreatedByEformUserId",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "CreatedByKind",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "CreatedByName",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "DeadlineDate",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "DeadlineTimeMinutes",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "EditVersion",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "FolderId",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "PurgeAfter",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "Source",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "SourceRef",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "AdhocTasks");

        migrationBuilder.DropColumn(
            name: "UploadedByUserId",
            table: "AdhocTaskPhotoVersions");

        migrationBuilder.DropColumn(
            name: "UploadedByWorkerId",
            table: "AdhocTaskPhotoVersions");

        migrationBuilder.DropColumn(
            name: "UploadedByUserId",
            table: "AdhocTaskPhotos");

        migrationBuilder.DropColumn(
            name: "UploadedByWorkerId",
            table: "AdhocTaskPhotos");

        migrationBuilder.DropColumn(
            name: "AuthorKind",
            table: "AdhocTaskCommentVersions");

        migrationBuilder.DropColumn(
            name: "AuthorName",
            table: "AdhocTaskCommentVersions");

        migrationBuilder.DropColumn(
            name: "AuthorUserId",
            table: "AdhocTaskCommentVersions");

        migrationBuilder.DropColumn(
            name: "ClientRequestId",
            table: "AdhocTaskCommentVersions");

        migrationBuilder.DropColumn(
            name: "AuthorKind",
            table: "AdhocTaskComments");

        migrationBuilder.DropColumn(
            name: "AuthorName",
            table: "AdhocTaskComments");

        migrationBuilder.DropColumn(
            name: "AuthorUserId",
            table: "AdhocTaskComments");

        migrationBuilder.DropColumn(
            name: "ClientRequestId",
            table: "AdhocTaskComments");
    }
}
