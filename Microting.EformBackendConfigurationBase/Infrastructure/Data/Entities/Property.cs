/*
The MIT License (MIT)

Copyright (c) 2007 - 2022 Microting A/S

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