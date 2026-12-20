using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddControlReports : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ControlReportFiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlReportId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                FileId = table.Column<int>(type: "int", nullable: false),
                UpdateCount = table.Column<int>(type: "int", nullable: false),
                LastCutOff = table.Column<DateTime>(type: "date", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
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
                table.PrimaryKey("PK_ControlReportFiles", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlReportFileVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlReportFileId = table.Column<int>(type: "int", nullable: false),
                ControlReportId = table.Column<int>(type: "int", nullable: false),
                PropertyId = table.Column<int>(type: "int", nullable: false),
                Year = table.Column<int>(type: "int", nullable: false),
                FileId = table.Column<int>(type: "int", nullable: false),
                UpdateCount = table.Column<int>(type: "int", nullable: false),
                LastCutOff = table.Column<DateTime>(type: "date", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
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
                table.PrimaryKey("PK_ControlReportFileVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlReports",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlSetId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ArchiveFolderId = table.Column<int>(type: "int", nullable: false),
                PropertyIdsJson = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ExcludedTemplateIdsJson = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ControlFolderId = table.Column<int>(type: "int", nullable: true),
                PeriodKind = table.Column<int>(type: "int", nullable: false),
                PeriodYear = table.Column<int>(type: "int", nullable: true),
                PeriodFrom = table.Column<DateTime>(type: "date", nullable: true),
                PeriodTo = table.Column<DateTime>(type: "date", nullable: true),
                DateFormat = table.Column<int>(type: "int", nullable: false),
                TableLayout = table.Column<int>(type: "int", nullable: false),
                Orientation = table.Column<int>(type: "int", nullable: false),
                Content = table.Column<int>(type: "int", nullable: false),
                AutoUpdate = table.Column<bool>(type: "tinyint(1)", nullable: false),
                NextRunOn = table.Column<DateTime>(type: "date", nullable: true),
                ClaimedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                LanguageId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ControlReports", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "ControlReportVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                ControlReportId = table.Column<int>(type: "int", nullable: false),
                ControlSetId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ArchiveFolderId = table.Column<int>(type: "int", nullable: false),
                PropertyIdsJson = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ExcludedTemplateIdsJson = table.Column<string>(type: "text", nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                ControlFolderId = table.Column<int>(type: "int", nullable: true),
                PeriodKind = table.Column<int>(type: "int", nullable: false),
                PeriodYear = table.Column<int>(type: "int", nullable: true),
                PeriodFrom = table.Column<DateTime>(type: "date", nullable: true),
                PeriodTo = table.Column<DateTime>(type: "date", nullable: true),
                DateFormat = table.Column<int>(type: "int", nullable: false),
                TableLayout = table.Column<int>(type: "int", nullable: false),
                Orientation = table.Column<int>(type: "int", nullable: false),
                Content = table.Column<int>(type: "int", nullable: false),
                AutoUpdate = table.Column<bool>(type: "tinyint(1)", nullable: false),
                NextRunOn = table.Column<DateTime>(type: "date", nullable: true),
                ClaimedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                LanguageId = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_ControlReportVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_ControlReportFiles_FileId",
            table: "ControlReportFiles",
            column: "FileId");

        migrationBuilder.CreateIndex(
            name: "UX_ControlReportFiles_Report_Property_Year",
            table: "ControlReportFiles",
            columns: new[] { "ControlReportId", "PropertyId", "Year" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ControlReports_AutoUpdate_NextRunOn",
            table: "ControlReports",
            columns: new[] { "AutoUpdate", "NextRunOn" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ControlReportFiles");

        migrationBuilder.DropTable(
            name: "ControlReportFileVersions");

        migrationBuilder.DropTable(
            name: "ControlReports");

        migrationBuilder.DropTable(
            name: "ControlReportVersions");
    }
}
