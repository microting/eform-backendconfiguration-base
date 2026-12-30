// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// A control set: the compliance templates rolled out together. Locked sets are Microting's and are
// matched by SourceKey (null for a tenant's own); SourceSetId is the set a copy was made from.
public class ControlSet : PnBase
{
    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    [StringLength(1000)]
    public string Description { get; set; }

    public bool IsLocked { get; set; }

    [StringLength(100)]
    public string SourceKey { get; set; }

    public int? SourceVersion { get; set; }

    public int? SourceSetId { get; set; }

    public DateTime? PublishClaimedAt { get; set; }

    public virtual ICollection<ControlSetTemplate> Templates { get; set; } = new List<ControlSetTemplate>();
}
