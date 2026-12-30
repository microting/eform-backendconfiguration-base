// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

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
