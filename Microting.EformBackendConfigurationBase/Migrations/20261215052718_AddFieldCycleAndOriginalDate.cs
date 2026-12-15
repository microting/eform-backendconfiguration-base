using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Microting.EformBackendConfigurationBase.Migrations;

/// <inheritdoc />
public partial class AddFieldCycleAndOriginalDate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "OriginalDate",
            table: "ComplianceVersions",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "OriginalDate",
            table: "Compliances",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "FieldCycleForStartDate",
            table: "AreaRulesPlanningVersions",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "FieldCycleShift",
            table: "AreaRulesPlanningVersions",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "FieldCycleStartDate",
            table: "AreaRulesPlanningVersions",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "FieldCycleForStartDate",
            table: "AreaRulePlannings",
            type: "datetime(6)",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "FieldCycleShift",
            table: "AreaRulePlannings",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "FieldCycleStartDate",
            table: "AreaRulePlannings",
            type: "datetime(6)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "OriginalDate",
            table: "ComplianceVersions");

        migrationBuilder.DropColumn(
            name: "OriginalDate",
            table: "Compliances");

        migrationBuilder.DropColumn(
            name: "FieldCycleForStartDate",
            table: "AreaRulesPlanningVersions");

        migrationBuilder.DropColumn(
            name: "FieldCycleShift",
            table: "AreaRulesPlanningVersions");

        migrationBuilder.DropColumn(
            name: "FieldCycleStartDate",
            table: "AreaRulesPlanningVersions");

        migrationBuilder.DropColumn(
            name: "FieldCycleForStartDate",
            table: "AreaRulePlannings");

        migrationBuilder.DropColumn(
            name: "FieldCycleShift",
            table: "AreaRulePlannings");

        migrationBuilder.DropColumn(
            name: "FieldCycleStartDate",
            table: "AreaRulePlannings");
    }
}
