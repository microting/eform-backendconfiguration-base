using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

// N4 (base release B): WorkerProfiles, WorkerRoles and WorkerGroupSettings, each with a *Versions table, for the
// Compliance (ny) Medarbejdere view. New tables only; WorkerRoles is seeded with the six roles of X5 (no Teamleder).
/// <inheritdoc />
public partial class WorkerProfilesAndRoles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "WorkerGroupSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                TagId = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Kind = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkerGroupSettings", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "WorkerGroupSettingVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                WorkerGroupSettingId = table.Column<int>(type: "int", nullable: false),
                TagId = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Kind = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkerGroupSettingVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "WorkerProfileVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                WorkerProfileId = table.Column<int>(type: "int", nullable: false),
                SiteId = table.Column<int>(type: "int", nullable: false),
                RoleId = table.Column<int>(type: "int", nullable: true),
                HireDate = table.Column<DateOnly>(type: "date", nullable: true),
                ReferencePeriodMonths = table.Column<int>(type: "int", nullable: true),
                ResignReason = table.Column<short>(type: "smallint", nullable: true),
                ResignReasonText = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Initials = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PhotoKey = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkerProfileVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "WorkerRoles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Key = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                IsLeader = table.Column<bool>(type: "tinyint(1)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkerRoles", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "WorkerRoleVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                WorkerRoleId = table.Column<int>(type: "int", nullable: false),
                Key = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                IsLeader = table.Column<bool>(type: "tinyint(1)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkerRoleVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "WorkerProfiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SiteId = table.Column<int>(type: "int", nullable: false),
                RoleId = table.Column<int>(type: "int", nullable: true),
                HireDate = table.Column<DateOnly>(type: "date", nullable: true),
                ReferencePeriodMonths = table.Column<int>(type: "int", nullable: true),
                ResignReason = table.Column<short>(type: "smallint", nullable: true),
                ResignReasonText = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Initials = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PhotoKey = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WorkflowState = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                CreatedByUserId = table.Column<int>(type: "int", nullable: false),
                UpdatedByUserId = table.Column<int>(type: "int", nullable: false),
                Version = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkerProfiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkerProfiles_WorkerRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "WorkerRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_WorkerGroupSettings_TagId",
            table: "WorkerGroupSettings",
            column: "TagId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkerProfiles_Initials",
            table: "WorkerProfiles",
            column: "Initials",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkerProfiles_RoleId",
            table: "WorkerProfiles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkerProfiles_SiteId",
            table: "WorkerProfiles",
            column: "SiteId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkerRoles_Key",
            table: "WorkerRoles",
            column: "Key",
            unique: true);

        // The six roles of X5, each with its first version row (as PnBase.Create writes them).
        migrationBuilder.Sql(@"
INSERT INTO `WorkerRoles` (`Id`, `Key`, `Name`, `SortOrder`, `IsLeader`, `CreatedAt`, `UpdatedAt`, `WorkflowState`,
    `CreatedByUserId`, `UpdatedByUserId`, `Version`)
VALUES
    (1, 'owner', 'Ejer', 1, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6), 'created', 0, 0, 1),
    (2, 'production-manager', 'Produktionschef', 2, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6), 'created', 0, 0, 1),
    (3, 'operations-manager', 'Driftsleder', 3, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6), 'created', 0, 0, 1),
    (4, 'section-manager', 'Afsnitsleder', 4, 1, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6), 'created', 0, 0, 1),
    (5, 'employee', 'Medarbejder', 5, 0, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6), 'created', 0, 0, 1),
    (6, 'apprentice', 'Elev/medhjælper', 6, 0, UTC_TIMESTAMP(6), UTC_TIMESTAMP(6), 'created', 0, 0, 1);");

        migrationBuilder.Sql(@"
INSERT INTO `WorkerRoleVersions` (`WorkerRoleId`, `Key`, `Name`, `SortOrder`, `IsLeader`, `CreatedAt`, `UpdatedAt`,
    `WorkflowState`, `CreatedByUserId`, `UpdatedByUserId`, `Version`)
SELECT `Id`, `Key`, `Name`, `SortOrder`, `IsLeader`, `CreatedAt`, `UpdatedAt`, `WorkflowState`, `CreatedByUserId`,
    `UpdatedByUserId`, `Version`
FROM `WorkerRoles` ORDER BY `Id`;");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "WorkerGroupSettings");

        migrationBuilder.DropTable(
            name: "WorkerGroupSettingVersions");

        migrationBuilder.DropTable(
            name: "WorkerProfiles");

        migrationBuilder.DropTable(
            name: "WorkerProfileVersions");

        migrationBuilder.DropTable(
            name: "WorkerRoleVersions");

        migrationBuilder.DropTable(
            name: "WorkerRoles");
    }
}
