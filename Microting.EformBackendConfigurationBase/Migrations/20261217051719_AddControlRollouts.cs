using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddControlRollouts : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ControlRolloutPropertyVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutPropertyId = table.Column<int>(type: "int", nullable: false),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                WorkerTagId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_ControlRolloutPropertyVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlRolloutRunVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutRunId = table.Column<int>(type: "int", nullable: false),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                RunNumber = table.Column<int>(type: "int", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                FinishedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                New = table.Column<int>(type: "int", nullable: false),
                Changed = table.Column<int>(type: "int", nullable: false),
                Unchanged = table.Column<int>(type: "int", nullable: false),
                LeftOut = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ControlRolloutRunVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlRollouts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlSetId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                DefaultStartDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                DefaultWorkerTagId = table.Column<int>(type: "int", nullable: false),
                StartHour = table.Column<double>(type: "double", nullable: false),
                Duration = table.Column<double>(type: "double", nullable: false),
                LastRunId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_ControlRollouts", x => x.Id);
                table.ForeignKey(
                    name: "FK_ControlRollouts_ControlSets_ControlSetId",
                    column: x => x.ControlSetId,
                    principalTable: "ControlSets",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlRolloutVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                ControlSetId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                DefaultStartDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                DefaultWorkerTagId = table.Column<int>(type: "int", nullable: false),
                StartHour = table.Column<double>(type: "double", nullable: false),
                Duration = table.Column<double>(type: "double", nullable: false),
                LastRunId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_ControlRolloutVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlTaskLinkVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlTaskLinkId = table.Column<int>(type: "int", nullable: false),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: true),
                LocationKey = table.Column<int>(type: "int", nullable: false),
                Part = table.Column<int>(type: "int", nullable: false),
                Generation = table.Column<int>(type: "int", nullable: false),
                AreaRulePlanningId = table.Column<int>(type: "int", nullable: false),
                ItemPlanningId = table.Column<int>(type: "int", nullable: false),
                State = table.Column<int>(type: "int", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WrittenCheckListId = table.Column<int>(type: "int", nullable: false),
                WrittenName = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                WrittenRepeatType = table.Column<int>(type: "int", nullable: false),
                WrittenRepeatEvery = table.Column<int>(type: "int", nullable: false),
                WrittenWorkerTagId = table.Column<int>(type: "int", nullable: false),
                LastRunId = table.Column<int>(type: "int", nullable: true),
                LastChange = table.Column<int>(type: "int", nullable: false),
                PendingChange = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                table.PrimaryKey("PK_ControlTaskLinkVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlTemplateDrafts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                ModelJson = table.Column<string>(type: "longtext", nullable: false)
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
                table.PrimaryKey("PK_ControlTemplateDrafts", x => x.Id);
                table.ForeignKey(
                    name: "FK_ControlTemplateDrafts_ControlTemplates_ControlTemplateId",
                    column: x => x.ControlTemplateId,
                    principalTable: "ControlTemplates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlTemplateDraftVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlTemplateDraftId = table.Column<int>(type: "int", nullable: false),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                ModelJson = table.Column<string>(type: "longtext", nullable: false)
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
                table.PrimaryKey("PK_ControlTemplateDraftVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlRolloutProperties",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                WorkerTagId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_ControlRolloutProperties", x => x.Id);
                table.ForeignKey(
                    name: "FK_ControlRolloutProperties_ControlRollouts_ControlRolloutId",
                    column: x => x.ControlRolloutId,
                    principalTable: "ControlRollouts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlRolloutRuns",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                RunNumber = table.Column<int>(type: "int", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                FinishedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                New = table.Column<int>(type: "int", nullable: false),
                Changed = table.Column<int>(type: "int", nullable: false),
                Unchanged = table.Column<int>(type: "int", nullable: false),
                LeftOut = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ControlRolloutRuns", x => x.Id);
                table.ForeignKey(
                    name: "FK_ControlRolloutRuns_ControlRollouts_ControlRolloutId",
                    column: x => x.ControlRolloutId,
                    principalTable: "ControlRollouts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlTaskLinks",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRolloutId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                PropertyLocationId = table.Column<int>(type: "int", nullable: true),
                LocationKey = table.Column<int>(type: "int", nullable: false),
                Part = table.Column<int>(type: "int", nullable: false),
                Generation = table.Column<int>(type: "int", nullable: false),
                AreaRulePlanningId = table.Column<int>(type: "int", nullable: false),
                ItemPlanningId = table.Column<int>(type: "int", nullable: false),
                State = table.Column<int>(type: "int", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                WrittenCheckListId = table.Column<int>(type: "int", nullable: false),
                WrittenName = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                WrittenRepeatType = table.Column<int>(type: "int", nullable: false),
                WrittenRepeatEvery = table.Column<int>(type: "int", nullable: false),
                WrittenWorkerTagId = table.Column<int>(type: "int", nullable: false),
                LastRunId = table.Column<int>(type: "int", nullable: true),
                LastChange = table.Column<int>(type: "int", nullable: false),
                PendingChange = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                table.PrimaryKey("PK_ControlTaskLinks", x => x.Id);
                table.ForeignKey(
                    name: "FK_ControlTaskLinks_ControlRollouts_ControlRolloutId",
                    column: x => x.ControlRolloutId,
                    principalTable: "ControlRollouts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ControlRolloutProperties_ControlRolloutId_PropertyId",
            table: "ControlRolloutProperties",
            columns: new[] { "ControlRolloutId", "PropertyId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ControlRolloutProperties_PropertyId",
            table: "ControlRolloutProperties",
            column: "PropertyId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlRolloutRuns_ControlRolloutId_RunNumber",
            table: "ControlRolloutRuns",
            columns: new[] { "ControlRolloutId", "RunNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ControlRollouts_ControlSetId",
            table: "ControlRollouts",
            column: "ControlSetId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlTaskLinks_AreaRulePlanningId",
            table: "ControlTaskLinks",
            column: "AreaRulePlanningId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlTaskLinks_ControlRolloutId",
            table: "ControlTaskLinks",
            column: "ControlRolloutId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlTaskLinks_ItemPlanningId",
            table: "ControlTaskLinks",
            column: "ItemPlanningId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlTaskLinks_PropertyLocationId",
            table: "ControlTaskLinks",
            column: "PropertyLocationId");

        migrationBuilder.CreateIndex(
            name: "UX_ControlTaskLinks_Property_Template_Location_Part_Generation",
            table: "ControlTaskLinks",
            columns: new[] { "PropertyId", "ControlTemplateId", "LocationKey", "Part", "Generation" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ControlTemplateDrafts_ControlTemplateId",
            table: "ControlTemplateDrafts",
            column: "ControlTemplateId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ControlRolloutProperties");

        migrationBuilder.DropTable(
            name: "ControlRolloutPropertyVersions");

        migrationBuilder.DropTable(
            name: "ControlRolloutRuns");

        migrationBuilder.DropTable(
            name: "ControlRolloutRunVersions");

        migrationBuilder.DropTable(
            name: "ControlRolloutVersions");

        migrationBuilder.DropTable(
            name: "ControlTaskLinks");

        migrationBuilder.DropTable(
            name: "ControlTaskLinkVersions");

        migrationBuilder.DropTable(
            name: "ControlTemplateDrafts");

        migrationBuilder.DropTable(
            name: "ControlTemplateDraftVersions");

        migrationBuilder.DropTable(
            name: "ControlRollouts");
    }
}
