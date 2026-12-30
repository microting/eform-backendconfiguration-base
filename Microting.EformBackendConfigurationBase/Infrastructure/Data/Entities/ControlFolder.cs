// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// A folder for compliance templates, shaped like AdhocFolder. Self-FK without cascade: folders are
// soft-deleted. Locked folders are Microting's and are matched by SourceKey (null for a tenant's own).
public class ControlFolder : PnBase
{
    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int? ParentId { get; set; }

    public virtual ControlFolder Parent { get; set; }

    public virtual ICollection<ControlFolder> Children { get; set; } = new List<ControlFolder>();

    public int SortOrder { get; set; }

    public bool IsLocked { get; set; }

    [StringLength(100)]
    public string SourceKey { get; set; }
}
