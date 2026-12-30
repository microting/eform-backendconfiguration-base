// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Const;

public class ControlTemplateVersion : PnBase
{
    public int ControlTemplateId { get; set; }

    public int CheckListId { get; set; }

    public int? ControlFolderId { get; set; }

    public ControlTemplateType Type { get; set; }

    public bool IsLocked { get; set; }

    [StringLength(100)]
    public string SourceKey { get; set; }

    public int? SourceVersion { get; set; }

    public int? SourceTemplateId { get; set; }

    public DateTime? PublishClaimedAt { get; set; }
}
