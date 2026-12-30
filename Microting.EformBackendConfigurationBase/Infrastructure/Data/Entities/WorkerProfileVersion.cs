// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

// PnBase.MapVersion copies WorkerProfile into this type by property name; the names must match WorkerProfile's.
public class WorkerProfileVersion : PnBase
{
    public int WorkerProfileId { get; set; }

    public int SiteId { get; set; }

    public int? RoleId { get; set; }

    public DateOnly? HireDate { get; set; }

    public int? ReferencePeriodMonths { get; set; }

    public short? ResignReason { get; set; }

    public string ResignReasonText { get; set; }

    [StringLength(3)]
    public string Initials { get; set; }

    public string PhotoKey { get; set; }
}
