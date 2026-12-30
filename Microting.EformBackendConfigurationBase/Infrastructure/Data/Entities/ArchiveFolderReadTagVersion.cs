// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class ArchiveFolderReadTagVersion : PnBase
{
    public int ArchiveFolderReadTagId { get; set; }

    public int ArchiveFolderId { get; set; }

    public int SdkTagId { get; set; }
}
