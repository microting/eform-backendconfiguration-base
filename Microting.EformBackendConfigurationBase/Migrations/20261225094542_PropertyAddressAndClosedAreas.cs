using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

// N2: nullable ClosedAt and ClosedByUserId on PropertyLocations(+Versions), and nullable Street, ZipCode, City,
// OwnerName and Source on Properties(+PropertieVersions). Additive only.
/// <inheritdoc />
public partial class PropertyAddressAndClosedAreas : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "ClosedAt",
            table: "PropertyLocationVersions",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ClosedByUserId",
            table: "PropertyLocationVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "ClosedAt",
            table: "PropertyLocations",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ClosedByUserId",
            table: "PropertyLocations",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "City",
            table: "PropertieVersions",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "OwnerName",
            table: "PropertieVersions",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "Source",
            table: "PropertieVersions",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "Street",
            table: "PropertieVersions",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "ZipCode",
            table: "PropertieVersions",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "City",
            table: "Properties",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "OwnerName",
            table: "Properties",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "Source",
            table: "Properties",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "Street",
            table: "Properties",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.AddColumn<string>(
            name: "ZipCode",
            table: "Properties",
            type: "longtext",
            nullable: true)
            .Annotation("MySql:CharSet", "utf8mb4");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ClosedAt",
            table: "PropertyLocationVersions");

        migrationBuilder.DropColumn(
            name: "ClosedByUserId",
            table: "PropertyLocationVersions");

        migrationBuilder.DropColumn(
            name: "ClosedAt",
            table: "PropertyLocations");

        migrationBuilder.DropColumn(
            name: "ClosedByUserId",
            table: "PropertyLocations");

        migrationBuilder.DropColumn(
            name: "City",
            table: "PropertieVersions");

        migrationBuilder.DropColumn(
            name: "OwnerName",
            table: "PropertieVersions");

        migrationBuilder.DropColumn(
            name: "Source",
            table: "PropertieVersions");

        migrationBuilder.DropColumn(
            name: "Street",
            table: "PropertieVersions");

        migrationBuilder.DropColumn(
            name: "ZipCode",
            table: "PropertieVersions");

        migrationBuilder.DropColumn(
            name: "City",
            table: "Properties");

        migrationBuilder.DropColumn(
            name: "OwnerName",
            table: "Properties");

        migrationBuilder.DropColumn(
            name: "Source",
            table: "Properties");

        migrationBuilder.DropColumn(
            name: "Street",
            table: "Properties");

        migrationBuilder.DropColumn(
            name: "ZipCode",
            table: "Properties");
    }
}
