// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

public class ControlFolderVersion : PnBase
{
    public int ControlFolderId { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int? ParentId { get; set; }

    public int SortOrder { get; set; }

    public bool IsLocked { get; set; }

    [StringLength(100)]
    public string SourceKey { get; set; }
}
