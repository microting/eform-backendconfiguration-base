using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddAppBadge : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Additive only: one new table (one row per worker, the open task count for the app-icon
        // badge) and an AppBadge opt-in flag (default false) on DeviceTokens/DeviceTokenVersions.
        //
        // The SQL is what EF generates for the model, guarded: MariaDB DDL is not transactional (see
        // AddTaskNotifications), and both the plugin and the service run Migrate() against this
        // database, so a process that dies part-way re-runs Up from the top, and every statement must
        // then be a no-op. The table carries its index in the one CREATE TABLE, so it exists in full
        // or not at all.
        migrationBuilder.Sql(@"
CREATE TABLE IF NOT EXISTS `WorkerTaskBadgeCounts` (
    `Id` int NOT NULL AUTO_INCREMENT,
    `SdkSiteId` int NOT NULL,
    `OpenTaskCount` int NOT NULL,
    `ComputedAtUtc` datetime(6) NOT NULL,
    `CreatedAtUtc` datetime(6) NOT NULL,
    `UpdatedAtUtc` datetime(6) NOT NULL,
    CONSTRAINT `PK_WorkerTaskBadgeCounts` PRIMARY KEY (`Id`),
    UNIQUE INDEX `UX_WorkerTaskBadgeCounts_SdkSiteId` (`SdkSiteId`)
) CHARACTER SET=utf8mb4;");

        // Opt-in for the app-icon badge. The database default keeps existing installs, old app
        // versions and older plugin/service builds (whose INSERT does not name the column) at false.
        migrationBuilder.Sql(
            "ALTER TABLE `DeviceTokens` ADD COLUMN IF NOT EXISTS `AppBadge` tinyint(1) NOT NULL DEFAULT FALSE;");
        migrationBuilder.Sql(
            "ALTER TABLE `DeviceTokenVersions` ADD COLUMN IF NOT EXISTS `AppBadge` tinyint(1) NOT NULL DEFAULT FALSE;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("ALTER TABLE `DeviceTokenVersions` DROP COLUMN IF EXISTS `AppBadge`;");
        migrationBuilder.Sql("ALTER TABLE `DeviceTokens` DROP COLUMN IF EXISTS `AppBadge`;");
        migrationBuilder.Sql("DROP TABLE IF EXISTS `WorkerTaskBadgeCounts`;");
    }
}
