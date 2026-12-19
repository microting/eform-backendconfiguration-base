using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddControlRuleHits : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ControlRuleHits",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlTaskLinkId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ComplianceId = table.Column<int>(type: "int", nullable: false),
                MicrotingSdkCaseId = table.Column<int>(type: "int", nullable: false),
                FieldId = table.Column<int>(type: "int", nullable: false),
                FieldRuleId = table.Column<int>(type: "int", nullable: false),
                Action = table.Column<int>(type: "int", nullable: false),
                Source = table.Column<int>(type: "int", nullable: false),
                EvidenceMissing = table.Column<bool>(type: "tinyint(1)", nullable: false),
                AdhocTaskId = table.Column<int>(type: "int", nullable: true),
                RemindOn = table.Column<DateTime>(type: "date", nullable: true),
                Text = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                table.PrimaryKey("PK_ControlRuleHits", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlRuleHitVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlRuleHitId = table.Column<int>(type: "int", nullable: false),
                ControlTaskLinkId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                ComplianceId = table.Column<int>(type: "int", nullable: false),
                MicrotingSdkCaseId = table.Column<int>(type: "int", nullable: false),
                FieldId = table.Column<int>(type: "int", nullable: false),
                FieldRuleId = table.Column<int>(type: "int", nullable: false),
                Action = table.Column<int>(type: "int", nullable: false),
                Source = table.Column<int>(type: "int", nullable: false),
                EvidenceMissing = table.Column<bool>(type: "tinyint(1)", nullable: false),
                AdhocTaskId = table.Column<int>(type: "int", nullable: true),
                RemindOn = table.Column<DateTime>(type: "date", nullable: true),
                Text = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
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
                table.PrimaryKey("PK_ControlRuleHitVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ControlRuleHits_AdhocTaskId",
            table: "ControlRuleHits",
            column: "AdhocTaskId");

        migrationBuilder.CreateIndex(
            name: "IX_ControlRuleHits_ControlTaskLinkId",
            table: "ControlRuleHits",
            column: "ControlTaskLinkId");

        migrationBuilder.CreateIndex(
            name: "UX_ControlRuleHits_Case_Field_Rule",
            table: "ControlRuleHits",
            columns: new[] { "MicrotingSdkCaseId", "FieldId", "FieldRuleId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ControlRuleHits");

        migrationBuilder.DropTable(
            name: "ControlRuleHitVersions");
    }
}
