using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

// Halebid points at the shared places (PropertyLocations) instead of its own TailBiteLocations. Halebid is new code
// with no production data worth keeping, so every TailBite* table is emptied; no other table is touched, except the
// new unique index on PropertyLocations.QrCode. Down restores the schema, not the rows.
/// <inheritdoc />
public partial class SharedAreasHalebid : Migration
{
    // Children first, each with its version table, so the Restrict FKs between them never refuse a delete.
    private static readonly string[] TailBiteTablesChildrenFirst =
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

    private static readonly string[] RenamedTables =
    {
        "TailBiteOccupancies", "TailBiteOccupancyVersions",
        "TailBiteOutbreaks", "TailBiteOutbreakVersions",
        "TailBiteRegistrationLocations", "TailBiteRegistrationLocationVersions",
        "TailBiteRules", "TailBiteRuleVersions"
    };

    // One open outbreak per place. Re-added in its old position (after ClosedBySiteId), so the table reads as before.
    private static string AddOpenKeySql(string locationColumn) =>
        "ALTER TABLE `TailBiteOutbreaks` ADD COLUMN `OpenKey` int AS " +
        "(CASE WHEN `ClosedAt` IS NULL AND COALESCE(`WorkflowState`, '') <> 'removed' THEN `" + locationColumn +
        "` ELSE NULL END) STORED AFTER `ClosedBySiteId`;";

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // 1. OpenKey is computed from LocationId, which MariaDB will not rename under it.
        migrationBuilder.DropIndex(
            name: "IX_TailBiteOutbreaks_OpenKey",
            table: "TailBiteOutbreaks");

        migrationBuilder.DropColumn(
            name: "OpenKey",
            table: "TailBiteOutbreaks");

        // 2. Empty every TailBite* table and its versions.
        foreach (var table in TailBiteTablesChildrenFirst)
        {
            migrationBuilder.Sql("DELETE FROM `" + table + "`;");
        }

        // 3. Halebid's own places are gone.
        migrationBuilder.DropTable(
            name: "TailBiteLocations");

        migrationBuilder.DropTable(
            name: "TailBiteLocationVersions");

        // 4. LocationId -> PropertyLocationId, indexes renamed with it.
        foreach (var table in RenamedTables)
        {
            migrationBuilder.RenameColumn(
                name: "LocationId",
                table: table,
                newName: "PropertyLocationId");
        }

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteOccupancies_LocationId_ValidFrom",
            table: "TailBiteOccupancies",
            newName: "IX_TailBiteOccupancies_PropertyLocationId_ValidFrom");

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteRegistrationLocations_RegistrationId_LocationId",
            table: "TailBiteRegistrationLocations",
            newName: "IX_TailBiteRegistrationLocations_RegistrationId_PropertyLocatio~");

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteRegistrationLocations_LocationId",
            table: "TailBiteRegistrationLocations",
            newName: "IX_TailBiteRegistrationLocations_PropertyLocationId");

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteRules_LocationId",
            table: "TailBiteRules",
            newName: "IX_TailBiteRules_PropertyLocationId");

        // 5. OpenKey again, the FKs to the shared places, and the unique QR code.
        migrationBuilder.Sql(AddOpenKeySql("PropertyLocationId"));

        migrationBuilder.CreateIndex(
            name: "IX_TailBiteOutbreaks_OpenKey",
            table: "TailBiteOutbreaks",
            column: "OpenKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TailBiteOutbreaks_PropertyLocationId",
            table: "TailBiteOutbreaks",
            column: "PropertyLocationId");

        migrationBuilder.CreateIndex(
            name: "IX_PropertyLocations_QrCode",
            table: "PropertyLocations",
            column: "QrCode",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_TailBiteOccupancies_PropertyLocations_PropertyLocationId",
            table: "TailBiteOccupancies",
            column: "PropertyLocationId",
            principalTable: "PropertyLocations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_TailBiteOutbreaks_PropertyLocations_PropertyLocationId",
            table: "TailBiteOutbreaks",
            column: "PropertyLocationId",
            principalTable: "PropertyLocations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_TailBiteRegistrationLocations_PropertyLocations_PropertyLoca~",
            table: "TailBiteRegistrationLocations",
            column: "PropertyLocationId",
            principalTable: "PropertyLocations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_TailBiteRules_PropertyLocations_PropertyLocationId",
            table: "TailBiteRules",
            column: "PropertyLocationId",
            principalTable: "PropertyLocations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_TailBiteOccupancies_PropertyLocations_PropertyLocationId",
            table: "TailBiteOccupancies");

        migrationBuilder.DropForeignKey(
            name: "FK_TailBiteOutbreaks_PropertyLocations_PropertyLocationId",
            table: "TailBiteOutbreaks");

        migrationBuilder.DropForeignKey(
            name: "FK_TailBiteRegistrationLocations_PropertyLocations_PropertyLoca~",
            table: "TailBiteRegistrationLocations");

        migrationBuilder.DropForeignKey(
            name: "FK_TailBiteRules_PropertyLocations_PropertyLocationId",
            table: "TailBiteRules");

        migrationBuilder.DropIndex(
            name: "IX_PropertyLocations_QrCode",
            table: "PropertyLocations");

        migrationBuilder.DropIndex(
            name: "IX_TailBiteOutbreaks_PropertyLocationId",
            table: "TailBiteOutbreaks");

        migrationBuilder.DropIndex(
            name: "IX_TailBiteOutbreaks_OpenKey",
            table: "TailBiteOutbreaks");

        migrationBuilder.DropColumn(
            name: "OpenKey",
            table: "TailBiteOutbreaks");

        foreach (var table in RenamedTables)
        {
            migrationBuilder.RenameColumn(
                name: "PropertyLocationId",
                table: table,
                newName: "LocationId");
        }

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteOccupancies_PropertyLocationId_ValidFrom",
            table: "TailBiteOccupancies",
            newName: "IX_TailBiteOccupancies_LocationId_ValidFrom");

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteRegistrationLocations_RegistrationId_PropertyLocatio~",
            table: "TailBiteRegistrationLocations",
            newName: "IX_TailBiteRegistrationLocations_RegistrationId_LocationId");

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteRegistrationLocations_PropertyLocationId",
            table: "TailBiteRegistrationLocations",
            newName: "IX_TailBiteRegistrationLocations_LocationId");

        migrationBuilder.RenameIndex(
            name: "IX_TailBiteRules_PropertyLocationId",
            table: "TailBiteRules",
            newName: "IX_TailBiteRules_LocationId");

        migrationBuilder.Sql(AddOpenKeySql("LocationId"));

        migrationBuilder.CreateIndex(
            name: "IX_TailBiteOutbreaks_OpenKey",
            table: "TailBiteOutbreaks",
            column: "OpenKey",
            unique: true);

        // As TailBiteFoundation made them.
        migrationBuilder.CreateTable(
            name: "TailBiteLocations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ParentId = table.Column<int>(type: "int", nullable: true),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                QrCode = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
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
                table.PrimaryKey("PK_TailBiteLocations", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "TailBiteLocationVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ParentId = table.Column<int>(type: "int", nullable: true),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                QrCode = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                TailBiteLocationId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_TailBiteLocationVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_TailBiteLocations_PropertyId_ParentId",
            table: "TailBiteLocations",
            columns: new[] { "PropertyId", "ParentId" });

        migrationBuilder.CreateIndex(
            name: "IX_TailBiteLocations_QrCode",
            table: "TailBiteLocations",
            column: "QrCode",
            unique: true);
    }
}
