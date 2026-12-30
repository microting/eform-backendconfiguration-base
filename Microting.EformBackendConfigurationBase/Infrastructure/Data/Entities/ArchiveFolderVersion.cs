// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class ArchiveFolderVersion : PnBase
{
    public int ArchiveFolderId { get; set; }

    public string Name { get; set; }

    public int? ParentId { get; set; }

    public bool IsDefault { get; set; }
}
