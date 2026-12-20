/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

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
