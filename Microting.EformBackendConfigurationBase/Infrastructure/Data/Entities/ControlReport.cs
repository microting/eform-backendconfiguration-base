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

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Const;

// A saved control report: the settings of one report over a control set, kept so it can be made again and, with
// AutoUpdate, brought up to date monthly into its archive folder. PropertyIdsJson null means every property,
// ExcludedTemplateIdsJson null means none excluded. NextRunOn and ClaimedAt drive the monthly updater. CreatedByUserId
// (from PnBase) is the saving user, whom the updater acts as. Every id is a loose key.
public class ControlReport : PnBase
{
    public int ControlSetId { get; set; }

    [StringLength(250)]
    public string Name { get; set; }

    public int ArchiveFolderId { get; set; }

    [Column(TypeName = "text")]
    public string PropertyIdsJson { get; set; }

    [Column(TypeName = "text")]
    public string ExcludedTemplateIdsJson { get; set; }

    public int? ControlFolderId { get; set; }

    public ControlReportPeriodKind PeriodKind { get; set; }

    public int? PeriodYear { get; set; }

    [Column(TypeName = "date")]
    public DateTime? PeriodFrom { get; set; }

    [Column(TypeName = "date")]
    public DateTime? PeriodTo { get; set; }

    public ControlReportDateFormat DateFormat { get; set; }

    public ControlReportTableLayout TableLayout { get; set; }

    public ControlReportOrientation Orientation { get; set; }

    public ControlReportContent Content { get; set; }

    public bool AutoUpdate { get; set; }

    [Column(TypeName = "date")]
    public DateTime? NextRunOn { get; set; }

    public DateTime? ClaimedAt { get; set; }

    public int LanguageId { get; set; }
}
