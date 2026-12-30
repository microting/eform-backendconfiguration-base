// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Const;

/// <summary>
/// Compliance (ny) logbooks (L2): one registration in a logbook. ClientKey is the app's entry UUID, the idempotency
/// key of every entry RPC. MicrotingSdkCaseId is the local SDK case (0 until made). ControlTemplateId and PropertyId
/// are copied from the placement and CheckListId from the case, so Status and the reports need neither the
/// placement nor the SDK database. Every id is a loose key.
/// </summary>
public class LogbookEntry : PnBase
{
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
