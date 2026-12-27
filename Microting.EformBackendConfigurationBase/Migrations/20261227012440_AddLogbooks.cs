using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddLogbooks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "LogbookEntryId",
            table: "ControlRuleHitVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "LogbookEntryId",
            table: "ControlRuleHits",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "LogbookEntries",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ClientKey = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                LogbookPlacementId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                SdkSiteId = table.Column<int>(type: "int", nullable: false),
                MicrotingSdkCaseId = table.Column<int>(type: "int", nullable: false),
                CheckListId = table.Column<int>(type: "int", nullable: false),
                State = table.Column<int>(type: "int", nullable: false),
                ClientCreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                SubmittedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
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
                table.PrimaryKey("PK_LogbookEntries", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "LogbookEntryVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                LogbookEntryId = table.Column<int>(type: "int", nullable: false),
                ClientKey = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                LogbookPlacementId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                SdkSiteId = table.Column<int>(type: "int", nullable: false),
                MicrotingSdkCaseId = table.Column<int>(type: "int", nullable: false),
                CheckListId = table.Column<int>(type: "int", nullable: false),
                State = table.Column<int>(type: "int", nullable: false),
                ClientCreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                SubmittedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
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
                table.PrimaryKey("PK_LogbookEntryVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "LogbookPlacements",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_LogbookPlacements", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "LogbookPlacementVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                LogbookPlacementId = table.Column<int>(type: "int", nullable: false),
                ControlTemplateId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_LogbookPlacementVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ControlRuleHits_LogbookEntryId",
            table: "ControlRuleHits",
            column: "LogbookEntryId");

        migrationBuilder.CreateIndex(
            name: "IX_LogbookEntries_ControlTemplateId_SubmittedAt",
            table: "LogbookEntries",
            columns: new[] { "ControlTemplateId", "SubmittedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_LogbookEntries_MicrotingSdkCaseId",
            table: "LogbookEntries",
            column: "MicrotingSdkCaseId");

        migrationBuilder.CreateIndex(
            name: "IX_LogbookEntries_PropertyId_SubmittedAt",
            table: "LogbookEntries",
            columns: new[] { "PropertyId", "SubmittedAt" });

        migrationBuilder.CreateIndex(
            name: "UX_LogbookEntries_ClientKey",
            table: "LogbookEntries",
            column: "ClientKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_LogbookPlacements_PropertyId",
            table: "LogbookPlacements",
            column: "PropertyId");

        migrationBuilder.CreateIndex(
            name: "UX_LogbookPlacements_Template_Property",
            table: "LogbookPlacements",
            columns: new[] { "ControlTemplateId", "PropertyId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "LogbookEntries");

        migrationBuilder.DropTable(
            name: "LogbookEntryVersions");

        migrationBuilder.DropTable(
            name: "LogbookPlacements");

        migrationBuilder.DropTable(
            name: "LogbookPlacementVersions");

        migrationBuilder.DropIndex(
            name: "IX_ControlRuleHits_LogbookEntryId",
            table: "ControlRuleHits");

        migrationBuilder.DropColumn(
            name: "LogbookEntryId",
            table: "ControlRuleHitVersions");

        migrationBuilder.DropColumn(
            name: "LogbookEntryId",
            table: "ControlRuleHits");
    }
}
