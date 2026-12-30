// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Const;

public class ControlReportVersion : PnBase
{
    public int ControlReportId { get; set; }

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
