// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;

public class ControlReportFileVersion : PnBase
{
    public int ControlReportFileId { get; set; }

    public int ControlReportId { get; set; }

    public int PropertyId { get; set; }

    public int Year { get; set; }

    public int FileId { get; set; }

    public int UpdateCount { get; set; }

    [Column(TypeName = "date")]
    public DateTime LastCutOff { get; set; }

    public DateTime? ClosedAt { get; set; }
}
