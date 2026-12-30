// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.EformBackendConfigurationBase.Infrastructure.Const;

// The control report enums, stored as int. They live here and not under Infrastructure.Data.Entities:
// PnBase.MapVersion skips every property whose type is in that namespace, so an enum there would never reach the
// *Versions row. The numbers are persisted: never renumber or reuse a value; add new values at the end.

/// <summary>The period a saved control report covers.</summary>
public enum ControlReportPeriodKind
{
    YearToDate = 1,
    CalendarYear = 2,
    Free = 3
}

/// <summary>How a date is written in the report.</summary>
public enum ControlReportDateFormat
{
    DayMonthName = 1,
    WeekdayDate = 2,
    Date = 3
}

/// <summary>Whether the dates run across the columns or down the rows.</summary>
public enum ControlReportTableLayout
{
    DatesInColumns = 1,
    DatesInRows = 2
}

/// <summary>The page orientation of the report.</summary>
public enum ControlReportOrientation
{
    Portrait = 1,
    Landscape = 2
}

/// <summary>The parts the report contains; a bit set.</summary>
[Flags]
public enum ControlReportContent
{
    None = 0,
    KeyFigures = 1,
    SubControls = 2,
    CommentsAndReminders = 4,
    Deviations = 8,
    ImageAppendix = 16
}
