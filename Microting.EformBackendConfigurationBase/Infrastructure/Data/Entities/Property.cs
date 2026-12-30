// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System;
using JetBrains.Annotations;

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;

public class Property: PnBase
{
    public string Name { get; set; }

    // ReSharper disable once InconsistentNaming
    public string CHR { get; set; }

    // ReSharper disable once InconsistentNaming
    public string CVR { get; set; }

    public string Address { get; set; }

    public virtual List<PropertySelectedLanguage> SelectedLanguages { get; set; }
        = new();

    public int? FolderId { get; set; }

    public int ItemPlanningTagId { get; set; }

    public int ComplianceStatus { get; set; }

    public int ComplianceStatusThirty { get; set; }

    public virtual List<PropertyWorker> PropertyWorkers { get; set; }
        = new();

    public virtual List<AreaProperty> AreaProperties { get; set; }
        = new();

    public bool WorkorderEnable { get; set; }

    public int? FolderIdForTasks { get; set; }

    public int? EntitySelectListAreas { get; set; }

    public int? EntitySelectListDeviceUsers { get; set; }

    public int? FolderIdForNewTasks { get; set; }

    public int? FolderIdForOngoingTasks { get; set; }

    public int? FolderIdForCompletedTasks { get; set; }

    public string? IndustryCode { get; set; }

    public bool IsFarm { get; set; }

    public int? EntitySearchListPoolWorkers { get; set; }

    public string MainMailAddress { get; set; }

    // IANA time zone id, e.g. "Europe/Copenhagen". Null means PropertyTimeZones.Default; resolve it
    // with PropertyTimeZones.Resolve. No UI yet.
    [System.ComponentModel.DataAnnotations.StringLength(64)]
    public string TimeZone { get; set; }

    public virtual List<PropertyFile> PropertyFiles { get; set; } = new();

    // Structured address, owner and origin (N2). Null on rows created before them; nothing reads them yet.
    public string Street { get; set; }

    public string ZipCode { get; set; }

    public string City { get; set; }

    public string OwnerName { get; set; }

    public string Source { get; set; }
}