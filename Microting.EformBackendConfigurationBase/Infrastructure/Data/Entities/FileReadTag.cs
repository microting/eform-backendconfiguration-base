// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

/// <summary>
/// One medarbejdergruppe that may read the file. These rows count only when File.OwnAccess is true.
/// OwnAccess with no rows means the file is open, even inside a restricted folder.
/// </summary>
public class FileReadTag : PnBase
{
    public int FileId { get; set; }

    public virtual File File { get; set; }

    // References SDK Tag.Id (different DB, so there is no nav prop; same pattern as AreaRulePlanningWorkerTag.TagId)
    public int SdkTagId { get; set; }
}
