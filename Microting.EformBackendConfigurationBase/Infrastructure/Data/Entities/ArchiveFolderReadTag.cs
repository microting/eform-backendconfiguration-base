// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

/// <summary>One medarbejdergruppe that may read the folder. No rows means the folder is open.</summary>
public class ArchiveFolderReadTag : PnBase
{
    public int ArchiveFolderId { get; set; }

    public virtual ArchiveFolder ArchiveFolder { get; set; }

    // References SDK Tag.Id (different DB, so there is no nav prop; same pattern as AreaRulePlanningWorkerTag.TagId)
    public int SdkTagId { get; set; }
}
