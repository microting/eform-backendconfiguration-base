using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

// Kemi's places become shared areas (PropertyLocations). Kemi is new code with no production data worth keeping, so
// the inventory (alert logs, stock entries, placements and their versions) is emptied, ChemicalLocations is dropped,
// placements point at PropertyLocations, and Kemi's own place data moves to the new ChemicalPlaceDetails. Settings,
// worker permissions, the register copy and every non-Kemi table keep their rows. Down restores the schema, not the
// rows.
/// <inheritdoc />
public partial class SharedAreasKemi : Migration
{
    // Children first, each with its version table, so the FKs between them never refuse a delete.
    private static readonly string[] InventoryTablesChildrenFirst =
    {
        "ChemicalAlertLogs", "ChemicalAlertLogVersions",
        "ChemicalStockEntries", "ChemicalStockEntryVersions",
        "ChemicalPlacements", "ChemicalPlacementVersions"
    };

    private static void EmptyInventory(MigrationBuilder migrationBuilder)
    {
        foreach (var table in InventoryTablesChildrenFirst)
        {
            migrationBuilder.Sql("DELETE FROM `" + table + "`;");
        }
    }

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        EmptyInventory(migrationBuilder);

        migrationBuilder.DropForeignKey(
            name: "FK_ChemicalPlacements_ChemicalLocations_LocationId",
            table: "ChemicalPlacements");

        migrationBuilder.DropTable(
            name: "ChemicalLocations");

        migrationBuilder.DropTable(
            name: "ChemicalLocationVersions");

        migrationBuilder.RenameColumn(
            name: "LocationId",
            table: "ChemicalPlacementVersions",
            newName: "PropertyLocationId");

        migrationBuilder.RenameColumn(
            name: "LocationId",
            table: "ChemicalPlacements",
            newName: "PropertyLocationId");

        migrationBuilder.RenameIndex(
            name: "IX_ChemicalPlacements_LocationId_RemovedAt",
            table: "ChemicalPlacements",
            newName: "IX_ChemicalPlacements_PropertyLocationId_RemovedAt");

        migrationBuilder.CreateTable(
            name: "ChemicalPlaceDetails",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PhotoFileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ChemicalPlaceDetails", x => x.Id);
                table.ForeignKey(
                    name: "FK_ChemicalPlaceDetails_PropertyLocations_PropertyLocationId",
                    column: x => x.PropertyLocationId,
                    principalTable: "PropertyLocations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ChemicalPlaceDetailVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ChemicalPlaceDetailId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PhotoFileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ChemicalPlaceDetailVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ChemicalPlaceDetails_PropertyLocationId",
            table: "ChemicalPlaceDetails",
            column: "PropertyLocationId",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_ChemicalPlacements_PropertyLocations_PropertyLocationId",
            table: "ChemicalPlacements",
            column: "PropertyLocationId",
            principalTable: "PropertyLocations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Placements now point at areas, which the restored ChemicalLocations would not hold.
        EmptyInventory(migrationBuilder);

        migrationBuilder.DropForeignKey(
            name: "FK_ChemicalPlacements_PropertyLocations_PropertyLocationId",
            table: "ChemicalPlacements");

        migrationBuilder.DropTable(
            name: "ChemicalPlaceDetails");

        migrationBuilder.DropTable(
            name: "ChemicalPlaceDetailVersions");

        migrationBuilder.RenameColumn(
            name: "PropertyLocationId",
            table: "ChemicalPlacementVersions",
            newName: "LocationId");

        migrationBuilder.RenameColumn(
            name: "PropertyLocationId",
            table: "ChemicalPlacements",
            newName: "LocationId");

        migrationBuilder.RenameIndex(
            name: "IX_ChemicalPlacements_PropertyLocationId_RemovedAt",
            table: "ChemicalPlacements",
            newName: "IX_ChemicalPlacements_LocationId_RemovedAt");

        migrationBuilder.CreateTable(
            name: "ChemicalLocations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PhotoFileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ChemicalLocations", x => x.Id);
                table.ForeignKey(
                    name: "FK_ChemicalLocations_Properties_PropertyId",
                    column: x => x.PropertyId,
                    principalTable: "Properties",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ChemicalLocationVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ChemicalLocationId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Description = table.Column<string>(type: "longtext", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PhotoFileName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ChemicalLocationVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ChemicalLocations_PropertyId_WorkflowState",
            table: "ChemicalLocations",
            columns: new[] { "PropertyId", "WorkflowState" });

        migrationBuilder.AddForeignKey(
            name: "FK_ChemicalPlacements_ChemicalLocations_LocationId",
            table: "ChemicalPlacements",
            column: "LocationId",
            principalTable: "ChemicalLocations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
