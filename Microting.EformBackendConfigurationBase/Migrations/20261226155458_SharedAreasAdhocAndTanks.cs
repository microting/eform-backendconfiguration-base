using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

// Shared areas in Adhoc and for slurry tanks (6c): new tables only. AdhocAreaPlaces links an Adhoc area to a shared area
// and AreaRulePlaces a tank's area rule to one; SharedAreaSwitchRuns logs each switch-on. Adhoc and the tank tasks keep
// their own rows as the truth, so every existing table, column, index and row stays as it was.
/// <inheritdoc />
public partial class SharedAreasAdhocAndTanks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AdhocAreaPlaces",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AdhocAreaId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AdhocAreaPlaces", x => x.Id);
                table.ForeignKey(
                    name: "FK_AdhocAreaPlaces_AdhocAreas_AdhocAreaId",
                    column: x => x.AdhocAreaId,
                    principalTable: "AdhocAreas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AdhocAreaPlaces_PropertyLocations_PropertyLocationId",
                    column: x => x.PropertyLocationId,
                    principalTable: "PropertyLocations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AdhocAreaPlaceVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AdhocAreaPlaceId = table.Column<int>(type: "int", nullable: false),
                AdhocAreaId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AdhocAreaPlaceVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AreaRulePlaces",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AreaRuleId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AreaRulePlaces", x => x.Id);
                table.ForeignKey(
                    name: "FK_AreaRulePlaces_AreaRules_AreaRuleId",
                    column: x => x.AreaRuleId,
                    principalTable: "AreaRules",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_AreaRulePlaces_PropertyLocations_PropertyLocationId",
                    column: x => x.PropertyLocationId,
                    principalTable: "PropertyLocations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AreaRulePlaceVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AreaRulePlaceId = table.Column<int>(type: "int", nullable: false),
                AreaRuleId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AreaRulePlaceVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "SharedAreaSwitchRuns",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                StartedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                FinishedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                StartedByUserId = table.Column<int>(type: "int", nullable: false),
                Linked = table.Column<int>(type: "int", nullable: false),
                Created = table.Column<int>(type: "int", nullable: false),
                Failed = table.Column<int>(type: "int", nullable: false),
                ErrorText = table.Column<string>(type: "longtext", nullable: true)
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
                table.PrimaryKey("PK_SharedAreaSwitchRuns", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "SharedAreaSwitchRunVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                SharedAreaSwitchRunId = table.Column<int>(type: "int", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                FinishedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                StartedByUserId = table.Column<int>(type: "int", nullable: false),
                Linked = table.Column<int>(type: "int", nullable: false),
                Created = table.Column<int>(type: "int", nullable: false),
                Failed = table.Column<int>(type: "int", nullable: false),
                ErrorText = table.Column<string>(type: "longtext", nullable: true)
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
                table.PrimaryKey("PK_SharedAreaSwitchRunVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_AdhocAreaPlaces_AdhocAreaId",
            table: "AdhocAreaPlaces",
            column: "AdhocAreaId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AdhocAreaPlaces_PropertyLocationId",
            table: "AdhocAreaPlaces",
            column: "PropertyLocationId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AreaRulePlaces_AreaRuleId",
            table: "AreaRulePlaces",
            column: "AreaRuleId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AreaRulePlaces_PropertyLocationId",
            table: "AreaRulePlaces",
            column: "PropertyLocationId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AdhocAreaPlaces");

        migrationBuilder.DropTable(
            name: "AdhocAreaPlaceVersions");

        migrationBuilder.DropTable(
            name: "AreaRulePlaces");

        migrationBuilder.DropTable(
            name: "AreaRulePlaceVersions");

        migrationBuilder.DropTable(
            name: "SharedAreaSwitchRuns");

        migrationBuilder.DropTable(
            name: "SharedAreaSwitchRunVersions");
    }
}
