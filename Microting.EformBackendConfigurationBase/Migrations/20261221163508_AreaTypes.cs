using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

// Area types: four new tables (AreaTypes, AreaTypeVersions, AreaTypeModules, AreaTypeModuleVersions) and an optional
// AreaTypeId on PropertyLocations and PropertyLocationVersions, with its index and foreign key. Additive only.
/// <inheritdoc />
public partial class AreaTypes : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "AreaTypeId",
            table: "PropertyLocationVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "AreaTypeId",
            table: "PropertyLocations",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "AreaTypeModuleVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AreaTypeModuleId = table.Column<int>(type: "int", nullable: false),
                AreaTypeId = table.Column<int>(type: "int", nullable: false),
                Module = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AreaTypeModuleVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AreaTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NameKey = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Kind = table.Column<int>(type: "int", nullable: false),
                Color = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                ClosedByUserId = table.Column<int>(type: "int", nullable: true),
                LiveNameKey = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: true, computedColumnSql: "CASE WHEN COALESCE(`WorkflowState`, '') <> 'removed' THEN `NameKey` ELSE NULL END", stored: true)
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
                table.PrimaryKey("PK_AreaTypes", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AreaTypeVersions",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AreaTypeId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                NameKey = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Kind = table.Column<int>(type: "int", nullable: false),
                Color = table.Column<string>(type: "varchar(7)", maxLength: 7, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                ClosedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                ClosedByUserId = table.Column<int>(type: "int", nullable: true),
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
                table.PrimaryKey("PK_AreaTypeVersions", x => x.Id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "AreaTypeModules",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AreaTypeId = table.Column<int>(type: "int", nullable: false),
                Module = table.Column<int>(type: "int", nullable: false),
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
                table.PrimaryKey("PK_AreaTypeModules", x => x.Id);
                table.ForeignKey(
                    name: "FK_AreaTypeModules_AreaTypes_AreaTypeId",
                    column: x => x.AreaTypeId,
                    principalTable: "AreaTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_PropertyLocations_AreaTypeId",
            table: "PropertyLocations",
            column: "AreaTypeId");

        migrationBuilder.CreateIndex(
            name: "IX_AreaTypeModules_AreaTypeId_Module",
            table: "AreaTypeModules",
            columns: new[] { "AreaTypeId", "Module" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AreaTypes_LiveNameKey",
            table: "AreaTypes",
            column: "LiveNameKey",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_PropertyLocations_AreaTypes_AreaTypeId",
            table: "PropertyLocations",
            column: "AreaTypeId",
            principalTable: "AreaTypes",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_PropertyLocations_AreaTypes_AreaTypeId",
            table: "PropertyLocations");

        migrationBuilder.DropTable(
            name: "AreaTypeModules");

        migrationBuilder.DropTable(
            name: "AreaTypeModuleVersions");

        migrationBuilder.DropTable(
            name: "AreaTypeVersions");

        migrationBuilder.DropTable(
            name: "AreaTypes");

        migrationBuilder.DropIndex(
            name: "IX_PropertyLocations_AreaTypeId",
            table: "PropertyLocations");

        migrationBuilder.DropColumn(
            name: "AreaTypeId",
            table: "PropertyLocationVersions");

        migrationBuilder.DropColumn(
            name: "AreaTypeId",
            table: "PropertyLocations");
    }
}
