// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Enum;

public class AreaRulePlanningVersion : PnBase
{
    public int AreaRulePlanningId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public int DayOfWeek { get; set; }

    public int DayOfMonth { get; set; }

    public int? RepeatEvery { get; set; }

    public int? RepeatType { get; set; }

    public int? RepeatEndMode { get; set; }

    public int? RepeatOccurrences { get; set; }

    public DateTime? RepeatUntilDate { get; set; }

    [StringLength(13)]
    public string? RepeatWeekdaysCsv { get; set; }

    public int? RepeatOrdinalWeek { get; set; }

    public bool Status { get; set; }

    public bool SendNotifications { get; set; }

    public AreaRuleT2AlarmsEnum Alarm { get; set; }

    public AreaRuleT2TypesEnum Type { get; set; }

    public int AreaRuleId { get; set; }

    public int ItemPlanningId { get; set; }

    public int? ItemPlanningTagId { get; set; }

    public int FolderId { get; set; }

    public bool HoursAndEnergyEnabled { get; set; }

    public int PropertyId { get; set; }

    public int AreaId { get; set; }

    public bool ComplianceEnabled { get; set; }

    public bool UseStartDateAsStartOfPeriod { get; set; }

    public DateTime? FieldCycleStartDate { get; set; }

    public DateTime? FieldCycleForStartDate { get; set; }

    public int? FieldCycleShift { get; set; }
}