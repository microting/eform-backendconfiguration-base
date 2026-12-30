// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations.Schema;
using Enum;

public class InboxSenderRuleVersion : PnBase
{
    public string Pattern { get; set; }

    public InboxSenderRuleKind Kind { get; set; }

    [ForeignKey("InboxSenderRule")]
    public int InboxSenderRuleId { get; set; }
}
