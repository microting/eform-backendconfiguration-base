// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using Enum;

/// <summary>An exact address ("jane.doe@example.org") or a domain ("@example.org").</summary>
public class InboxSenderRule : PnBase
{
    [Required]
    [StringLength(254)]
    public string Pattern { get; set; }

    public InboxSenderRuleKind Kind { get; set; }
}
