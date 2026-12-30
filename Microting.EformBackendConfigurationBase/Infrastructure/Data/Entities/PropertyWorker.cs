// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.ComponentModel.DataAnnotations;

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

public class PropertyWorker : PnBase
{
    public int PropertyId { get; set; }

    public virtual Property Property { get; set; }

    public int WorkerId { get; set; }

    public virtual List<WorkorderCase> WorkorderCases { get; set; }
        = new();

    public int? EntityItemId { get; set; }

    public bool? TaskManagementEnabled { get; set; } = true;

    [StringLength(50)]
    public string PinCode { get; set; }

    [StringLength(50)]
    public string EmployeeNo { get; set; }

    public bool TailBiteManager { get; set; }
}