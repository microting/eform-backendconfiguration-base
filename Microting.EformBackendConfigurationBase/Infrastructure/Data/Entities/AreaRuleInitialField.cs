// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using Enum;

public class AreaRuleInitialField: PnBase
{
    public string EformName { get; set; }

    public bool Notifications { get; set; }

    public int? RepeatEvery { get; set; }

    public int? RepeatType { get; set; }

    public int? DayOfWeek { get; set; }

    public AreaRuleT2TypesEnum? Type { get; set; }

    public AreaRuleT2AlarmsEnum? Alarm { get; set; }

    public DateTime? EndDate { get; set; }

    public int AreaRuleId { get; set; }

    public virtual AreaRule AreaRule { get; set; }

    public bool ComplianceEnabled { get; set; }
}