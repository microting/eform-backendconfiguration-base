using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class EgenkontrolRuns : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "PlannedStartDate",
            table: "ControlTaskLinkVersions",
            type: "date",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "PlannedStartDate",
            table: "ControlTaskLinks",
            type: "date",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "AddedInVersion",
            table: "ControlSetTemplateVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "AddedInVersion",
            table: "ControlSetTemplates",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "SeenRunNumber",
            table: "ControlRolloutPropertyVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "SeenRunNumber",
            table: "ControlRolloutProperties",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "ControlRolloutTemplates",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                ControlSetTemplateId = table.Column<int>(type: "int", nullable: false),
                StartDate = table.Column<DateTime>(type: "date", nullable: true),
                WorkerTagId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_ControlRolloutTemplates", x => x.Id);
                table.ForeignKey(
                    name: "FK_ControlRolloutTemplates_ControlRollouts_ControlRolloutId",
                    column: x => x.ControlRolloutId,
                    principalTable: "ControlRollouts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ControlRolloutTemplates_ControlSetTemplates_ControlSetTempla~",
                    column: x => x.ControlSetTemplateId,
                    principalTable: "ControlSetTemplates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlRolloutTemplateVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutTemplateId = table.Column<int>(type: "int", nullable: false),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                ControlSetTemplateId = table.Column<int>(type: "int", nullable: false),
                StartDate = table.Column<DateTime>(type: "date", nullable: true),
                WorkerTagId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_ControlRolloutTemplateVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ControlRolloutTemplates_ControlSetTemplateId",
            table: "ControlRolloutTemplates",
            column: "ControlSetTemplateId");

        migrationBuilder.CreateIndex(
            name: "UX_ControlRolloutTemplates_Rollout_SetTemplate",
            table: "ControlRolloutTemplates",
            columns: new[] { "ControlRolloutId", "ControlSetTemplateId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ControlRolloutTemplates");

        migrationBuilder.DropTable(
            name: "ControlRolloutTemplateVersions");

        migrationBuilder.DropColumn(
            name: "PlannedStartDate",
            table: "ControlTaskLinkVersions");

        migrationBuilder.DropColumn(
            name: "PlannedStartDate",
            table: "ControlTaskLinks");

        migrationBuilder.DropColumn(
            name: "AddedInVersion",
            table: "ControlSetTemplateVersions");

        migrationBuilder.DropColumn(
            name: "AddedInVersion",
            table: "ControlSetTemplates");

        migrationBuilder.DropColumn(
            name: "SeenRunNumber",
            table: "ControlRolloutPropertyVersions");

        migrationBuilder.DropColumn(
            name: "SeenRunNumber",
            table: "ControlRolloutProperties");
    }
}
