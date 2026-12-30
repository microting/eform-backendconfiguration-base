// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// A folder for Adhoc tasks (spec §12). Self-FK without cascade: folders are soft-deleted.
public class AdhocFolder : PnBase
{
    [StringLength(250)]
    public string Name { get; set; }

    public int? ParentId { get; set; }

    public virtual AdhocFolder Parent { get; set; }

    public virtual ICollection<AdhocFolder> Children { get; set; } = new List<AdhocFolder>();

    public int SortOrder { get; set; }
}
