// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// A folder in the archive tree, which is shared by all properties of the tenant. It has at most two
/// levels: a top folder (ParentId null) and its subfolders. The plugin service enforces the depth rule
/// and the rule that names are unique per parent. Exactly one folder has IsDefault: the
/// AddArchiveFolders migration creates it as "Arkiv". It is never deleted, moved or restricted.
/// </summary>
public class ArchiveFolder : PnBase
{
    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int? ParentId { get; set; }

    public virtual ArchiveFolder Parent { get; set; }

    public virtual List<ArchiveFolder> Children { get; set; } = new();

    public bool IsDefault { get; set; }

    public virtual List<ArchiveFolderReadTag> ReadTags { get; set; } = new();

    public virtual List<File> Files { get; set; } = new();
}
