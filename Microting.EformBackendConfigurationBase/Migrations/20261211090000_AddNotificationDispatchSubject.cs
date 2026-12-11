using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddNotificationDispatchSubject : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Four nullable columns at the end of NotificationDispatches: the pushed title and body, and the
        // entity the push is about. Additive only, so an 11.0.8 build's INSERT (which names its columns)
        // keeps working. Hand-written with MariaDB's IF NOT EXISTS because the plugin and the service
        // both run Migrate() on the same database (same reasoning as AddNotificationSendLog). One
        // statement, so a pod that dies mid-way leaves either all four columns or none.
        migrationBuilder.Sql(@"
ALTER TABLE `NotificationDispatches`
    ADD COLUMN IF NOT EXISTS `Title` varchar(255) CHARACTER SET utf8mb4 NULL,
    ADD COLUMN IF NOT EXISTS `Body` varchar(500) CHARACTER SET utf8mb4 NULL,
    ADD COLUMN IF NOT EXISTS `SubjectType` tinyint unsigned NULL,
    ADD COLUMN IF NOT EXISTS `SubjectId` int NULL;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
ALTER TABLE `NotificationDispatches`
    DROP COLUMN IF EXISTS `SubjectId`,
    DROP COLUMN IF EXISTS `SubjectType`,
    DROP COLUMN IF EXISTS `Body`,
    DROP COLUMN IF EXISTS `Title`;");
    }
}
