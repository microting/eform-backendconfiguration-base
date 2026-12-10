using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddUserNotificationPreferences : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Additive only: two new tables, per-person notification preferences (Adhoc M6 phase 4) and their
        // versions. The column defaults are UserNotificationPreferenceDefaults (quiet hours on 21:00-07:00,
        // every category on, GPS off, e-mail as a daily summary).
        //
        // The SQL is what EF generates for the model, guarded: MariaDB DDL is not transactional (see
        // AddTaskNotifications) and both the plugin and the service run Migrate(), so a process that dies
        // part-way re-runs Up from the top and every statement must then be a no-op. Each table carries its
        // indexes in its one CREATE TABLE, so it exists in full or not at all.
        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `UserNotificationPreferences` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SdkSiteId` int NULL,
    `AppId` varchar(32) CHARACTER SET utf8mb4 NULL,
    `EformUserId` int NULL,
    `QuietHoursEnabled` tinyint(1) NOT NULL DEFAULT TRUE,
    `QuietStartMinutes` int NOT NULL DEFAULT 1260,
    `QuietEndMinutes` int NOT NULL DEFAULT 420,
    `NewTaskEnabled` tinyint(1) NOT NULL DEFAULT TRUE,
    `CommentEnabled` tinyint(1) NOT NULL DEFAULT TRUE,
    `CompletedEnabled` tinyint(1) NOT NULL DEFAULT TRUE,
    `OverdueEnabled` tinyint(1) NOT NULL DEFAULT TRUE,
    `GpsOnCompletion` tinyint(1) NOT NULL DEFAULT FALSE,
    `EmailMode` int NOT NULL DEFAULT 2,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_UserNotificationPreferences` PRIMARY KEY (`Id`),
    UNIQUE INDEX `IX_UserNotificationPreferences_EformUserId` (`EformUserId`),
    UNIQUE INDEX `IX_UserNotificationPreferences_SdkSiteId_AppId` (`SdkSiteId`, `AppId`)
) CHARACTER SET=utf8mb4;");

        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `UserNotificationPreferenceVersions` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `UserNotificationPreferenceId` int NOT NULL,
    `SdkSiteId` int NULL,
    `AppId` longtext CHARACTER SET utf8mb4 NULL,
    `EformUserId` int NULL,
    `QuietHoursEnabled` tinyint(1) NOT NULL,
    `QuietStartMinutes` int NOT NULL,
    `QuietEndMinutes` int NOT NULL,
    `NewTaskEnabled` tinyint(1) NOT NULL,
    `CommentEnabled` tinyint(1) NOT NULL,
    `CompletedEnabled` tinyint(1) NOT NULL,
    `OverdueEnabled` tinyint(1) NOT NULL,
    `GpsOnCompletion` tinyint(1) NOT NULL,
    `EmailMode` int NOT NULL,
    `CreatedAt` datetime(6) NOT NULL,
    `UpdatedAt` datetime(6) NULL,
    `WorkflowState` varchar(255) CHARACTER SET utf8mb4 NULL,
    `CreatedByUserId` int NOT NULL,
    `UpdatedByUserId` int NOT NULL,
    `Version` int NOT NULL,
    CONSTRAINT `PK_UserNotificationPreferenceVersions` PRIMARY KEY (`Id`)
) CHARACTER SET=utf8mb4;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP TABLE IF EXISTS `UserNotificationPreferenceVersions`;");
        migrationBuilder.Sql("DROP TABLE IF EXISTS `UserNotificationPreferences`;");
    }
}
