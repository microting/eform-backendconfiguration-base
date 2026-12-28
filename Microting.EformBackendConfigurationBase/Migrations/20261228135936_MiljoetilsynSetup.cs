using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class MiljoetilsynSetup : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ControlSetupElements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ControlSetTemplateId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: true),
                LocationKey = table.Column<int>(type: "int", nullable: false),
                ControlTemplateId = table.Column<int>(type: "int", nullable: true),
                NoTemplate = table.Column<bool>(type: "tinyint(1)", nullable: false),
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
                table.PrimaryKey("PK_ControlSetupElements", x => x.Id);
                table.ForeignKey(
                    name: "FK_ControlSetupElements_ControlRollouts_ControlRolloutId",
                    column: x => x.ControlRolloutId,
                    principalTable: "ControlRollouts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ControlSetupElements_ControlSetTemplates_ControlSetTemplateId",
                    column: x => x.ControlSetTemplateId,
                    principalTable: "ControlSetTemplates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ControlSetupElements_PropertyLocations_PropertyLocationId",
                    column: x => x.PropertyLocationId,
                    principalTable: "PropertyLocations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlSetupElementVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlSetupElementId = table.Column<int>(type: "int", nullable: false),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ControlSetTemplateId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: true),
                LocationKey = table.Column<int>(type: "int", nullable: false),
                ControlTemplateId = table.Column<int>(type: "int", nullable: true),
                NoTemplate = table.Column<bool>(type: "tinyint(1)", nullable: false),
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
                table.PrimaryKey("PK_ControlSetupElementVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "PropertyTanks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
                IsOpen = table.Column<bool>(type: "tinyint(1)", nullable: false),
                HasAlarm = table.Column<bool>(type: "tinyint(1)", nullable: false),
                ChangedFrom = table.Column<DateOnly>(type: "date", nullable: true),
                Note = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ClosedReason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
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
                table.PrimaryKey("PK_PropertyTanks", x => x.Id);
                table.ForeignKey(
                    name: "FK_PropertyTanks_PropertyLocations_PropertyLocationId",
                    column: x => x.PropertyLocationId,
                    principalTable: "PropertyLocations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "PropertyTankVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                PropertyTankId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: false),
                IsOpen = table.Column<bool>(type: "tinyint(1)", nullable: false),
                HasAlarm = table.Column<bool>(type: "tinyint(1)", nullable: false),
                ChangedFrom = table.Column<DateOnly>(type: "date", nullable: true),
                Note = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ClosedReason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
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
                table.PrimaryKey("PK_PropertyTankVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ControlSetupElements_ControlSetTemplateId",
            table: "ControlSetupElements",
            column: "ControlSetTemplateId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlSetupElements_PropertyId",
            table: "ControlSetupElements",
            column: "PropertyId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlSetupElements_PropertyLocationId",
            table: "ControlSetupElements",
            column: "PropertyLocationId");

        migrationBuilder.CreateIndex(
            name: "UX_ControlSetupElements_Rollout_Property_SetTemplate_Location",
            table: "ControlSetupElements",
            columns: new[] { "ControlRolloutId", "PropertyId", "ControlSetTemplateId", "LocationKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PropertyTanks_PropertyLocationId",
            table: "PropertyTanks",
            column: "PropertyLocationId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ControlSetupElements");

        migrationBuilder.DropTable(
            name: "ControlSetupElementVersions");

        migrationBuilder.DropTable(
            name: "PropertyTanks");

        migrationBuilder.DropTable(
            name: "PropertyTankVersions");
    }
}
