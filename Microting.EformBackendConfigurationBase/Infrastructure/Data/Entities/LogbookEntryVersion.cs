// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Const;

// PnBase.MapVersion copies LogbookEntry into this type by property name; the names must match.
public class LogbookEntryVersion : PnBase
{
    public int LogbookEntryId { get; set; }

    [Required]
    [StringLength(64)]
    public string ClientKey { get; set; }

    public int ControlTemplateId { get; set; }

    public int LogbookPlacementId { get; set; }

    public int PropertyId { get; set; }

    public int SdkSiteId { get; set; }

    public int MicrotingSdkCaseId { get; set; }

    public int CheckListId { get; set; }

    public LogbookEntryState State { get; set; }

    public DateTime? ClientCreatedAt { get; set; }

    public DateTime? SubmittedAt { get; set; }
}
