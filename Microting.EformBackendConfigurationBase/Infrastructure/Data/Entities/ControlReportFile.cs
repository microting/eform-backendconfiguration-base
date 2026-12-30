// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;

// The archive file of one saved report for one property and year: FileId is the archive file (a loose key), kept
// and brought up to date until the year is closed (ClosedAt). LastCutOff is the date the file last covered up to.
// One row per (ControlReportId, PropertyId, Year). Every id is a loose key.
public class ControlReportFile : PnBase
{
    public int ControlReportId { get; set; }

    public int PropertyId { get; set; }

    public int Year { get; set; }

    public int FileId { get; set; }

    public int UpdateCount { get; set; }

    [Column(TypeName = "date")]
    public DateTime LastCutOff { get; set; }

    public DateTime? ClosedAt { get; set; }
}
