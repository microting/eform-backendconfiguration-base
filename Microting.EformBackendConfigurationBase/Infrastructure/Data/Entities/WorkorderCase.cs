// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Enum;

public class WorkorderCase : PnBase
{
    public Guid? GroupId { get; set; }

    public int PropertyWorkerId { get; set; }

    public virtual PropertyWorker PropertyWorker { get; set; }

    public int CaseId { get; set; }

    public CaseStatusesEnum CaseStatusesEnum { get; set; }

    // id case with new task
    public int? ParentWorkorderCaseId { get; set; }

    public virtual WorkorderCase ParentWorkorderCase { get; set; }

    public int? EntityItemIdForArea { get; set; }

    public string SelectedAreaName { get; set; }

    public string CreatedByName { get; set; }

    public string CreatedByText { get; set; }

    public string Description { get; set; }

    public DateTime CaseInitiated { get; set; }

    public string LastUpdatedByName { get; set; }

    public string LastAssignedToName { get; set; }

    public bool LeadingCase { get; set; }

    public string Priority { get; set; }

    public int? CreatedBySdkSiteId { get; set; }

    public int? UpdatedBySdkSiteId { get; set; }

    public int? AssignedToSdkSiteId { get; set; }
}