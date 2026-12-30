// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

// The Compliance (ny) Medarbejdere fields of one worker (N4, M7), keyed by the SDK Sites.Id like LederAssignment.
// No foreign key to Sites: the SDK lives in another database. The unique indexes on SiteId and Initials are
// unfiltered, so removed and resigned workers keep theirs (initials are never reused). Read only by the new view.
public class WorkerProfile : PnBase
{
    public int SiteId { get; set; }

    // The worker's role (WorkerRoles); grants nothing in v1 (M1).
    public int? RoleId { get; set; }

    // Nullable: required on Opret only (HIRE); workers made on the old page have none.
    public DateOnly? HireDate { get; set; }

    // The 48-hour rule's reference period, 4 or 12; stored only (X2).
    public int? ReferencePeriodMonths { get; set; }

    // One of the five resign reasons; ResignReasonText holds the free text for "Andet".
    public short? ResignReason { get; set; }

    public string ResignReasonText { get; set; }

    [StringLength(3)]
    public string Initials { get; set; }

    public string PhotoKey { get; set; }
}
