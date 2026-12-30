// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Const;

// A compliance template: the SDK form (CheckListId, a loose key: the SDK is another database; 0 while the
// template is being created) plus what the SDK has no place for. Locked templates are Microting's and are
// matched by SourceKey; SourceTemplateId is the template a copy was made from.
public class ControlTemplate : PnBase
{
    public int CheckListId { get; set; }

    public int? ControlFolderId { get; set; }

    public virtual ControlFolder ControlFolder { get; set; }

    public ControlTemplateType Type { get; set; }

    public bool IsLocked { get; set; }

    [StringLength(100)]
    public string SourceKey { get; set; }

    public int? SourceVersion { get; set; }

    public int? SourceTemplateId { get; set; }

    public DateTime? PublishClaimedAt { get; set; }

    public virtual ICollection<ControlTemplateField> Fields { get; set; } = new List<ControlTemplateField>();
}
