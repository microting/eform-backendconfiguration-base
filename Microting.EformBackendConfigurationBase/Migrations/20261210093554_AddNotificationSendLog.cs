using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddNotificationSendLog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Additive only: three new log tables (the push notification send log) and one secondary index
        // on TaskNotifications. No existing column is touched.
        //
        // The SQL is what EF generates for the model, guarded: MariaDB DDL is not transactional (see
        // AddTaskNotifications) and both the plugin and the service run Migrate(), so a process that dies
        // part-way re-runs Up from the top and every statement must then be a no-op. Each table carries
        // its PK, indexes and FK in its one CREATE TABLE, so it exists in full or not at all.
        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `NotificationDispatches` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `DispatchedAtUtc` datetime(6) NOT NULL,
    `Kind` tinyint unsigned NOT NULL,
    `Sender` tinyint unsigned NOT NULL,
    `AppId` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `SdkSiteId` int NOT NULL,
    `TaskNotificationId` bigint NULL,
    `PropertyId` int NULL,
    `AreaRulePlanningId` int NULL,
    `PlanDayKey` varchar(10) CHARACTER SET utf8mb4 NULL,
    `PlannedStartUtc` datetime(6) NULL,
    `DeviceCount` int NOT NULL,
    `SuccessCount` int NOT NULL,
    `FailureCount` int NOT NULL,
    `PrunedCount` int NOT NULL,
    `ErrorCode` varchar(64) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_NotificationDispatches` PRIMARY KEY (`Id`),
    INDEX `IX_NotificationDispatches_DispatchedAtUtc` (`DispatchedAtUtc`),
    INDEX `IX_NotificationDispatches_SdkSiteId_DispatchedAtUtc` (`SdkSiteId`, `DispatchedAtUtc`),
    INDEX `IX_NotificationDispatches_Kind_DispatchedAtUtc` (`Kind`, `DispatchedAtUtc`),
    INDEX `IX_NotificationDispatches_TaskNotificationId` (`TaskNotificationId`)
) CHARACTER SET=utf8mb4;");

        // DeviceTokenId deliberately has no FK: a reference and a snapshot, never the FCM token.
        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `NotificationDispatchDeviceFailures` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `NotificationDispatchId` bigint NOT NULL,
    `DeviceTokenId` int NOT NULL,
    `Platform` varchar(50) CHARACTER SET utf8mb4 NULL,
    `AppVersion` varchar(32) CHARACTER SET utf8mb4 NULL,
    `DeviceModel` varchar(128) CHARACTER SET utf8mb4 NULL,
    `OsVersion` varchar(64) CHARACTER SET utf8mb4 NULL,
    `ErrorCode` varchar(64) CHARACTER SET utf8mb4 NOT NULL,
    `Pruned` tinyint(1) NOT NULL,
    CONSTRAINT `PK_NotificationDispatchDeviceFailures` PRIMARY KEY (`Id`),
    INDEX `IX_NotificationDispatchDeviceFailures_DeviceTokenId` (`DeviceTokenId`),
    INDEX `IX_NotificationDispatchDeviceFailures_NotificationDispatchId` (`NotificationDispatchId`),
    CONSTRAINT `FK_NotificationDispatchDeviceFailures_DispatchId` FOREIGN KEY (`NotificationDispatchId`)
        REFERENCES `NotificationDispatches` (`Id`) ON DELETE CASCADE
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `SilentPushDailyCounts` (
    `Id` bigint NOT NULL AUTO_INCREMENT,
    `DayUtc` date NOT NULL,
    `SdkSiteId` int NOT NULL,
    `Kind` tinyint unsigned NOT NULL,
    `AppId` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    `DispatchCount` int NOT NULL,
    `DeviceCount` int NOT NULL,
    `SuccessCount` int NOT NULL,
    `FailureCount` int NOT NULL,
    `PrunedCount` int NOT NULL,
    `UpdatedAtUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_SilentPushDailyCounts` PRIMARY KEY (`Id`),
    UNIQUE INDEX `UX_SilentPushDailyCounts_Day_Site_Kind_App` (`DayUtc`, `SdkSiteId`, `Kind`, `AppId`)
) CHARACTER SET=utf8mb4;");

        // EF's CreateIndex with MariaDB's IF NOT EXISTS (same reasoning as
        // AddAreaRulePlanningItemPlanningIdIndex). InnoDB builds it online; on Galera it runs as TOI.
        migrationBuilder.Sql(
            "CREATE INDEX IF NOT EXISTS `IX_TaskNotifications_SendAtUtc_State` ON `TaskNotifications` (`SendAtUtc`, `State`);");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP INDEX IF EXISTS `IX_TaskNotifications_SendAtUtc_State` ON `TaskNotifications`;");
        migrationBuilder.Sql("DROP TABLE IF EXISTS `SilentPushDailyCounts`;");
        migrationBuilder.Sql("DROP TABLE IF EXISTS `NotificationDispatchDeviceFailures`;");
        migrationBuilder.Sql("DROP TABLE IF EXISTS `NotificationDispatches`;");
    }
}
