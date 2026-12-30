// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using Const;

// A condition on one SDK field (FieldId, a loose key) and what happens when it holds. Stored only in part 2.
public class FieldRule : PnBase
{
    public int FieldId { get; set; }

    public FieldRuleCondition Condition { get; set; }

    [StringLength(255)]
    public string ConditionValue { get; set; }

    public FieldRuleAction Action { get; set; }

    [StringLength(255)]
    public string ActionValue { get; set; }

    public int DisplayIndex { get; set; }
}
