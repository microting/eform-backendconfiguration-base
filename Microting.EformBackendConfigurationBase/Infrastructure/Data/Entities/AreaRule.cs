// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;
using Enum;

public class AreaRule: PnBase
{
    public int AreaId { get; set; }

    public virtual Area Area { get; set; }

    public int PropertyId { get; set; }

    public virtual Property Property { get; set; }

    public int? EformId { get; set; }

    public string EformName { get; set; }

    public int FolderId { get; set; }

    public string FolderName { get; set; }

    public AreaRuleT2AlarmsEnum? Alarm { get; set; }

    public AreaRuleT2TypesEnum? Type { get; set; }

    public bool? ChecklistStable { get; set; }

    public bool? TailBite { get; set; }

    public int DayOfWeek { get; set; }

    public int GroupItemId { get; set; }

    public bool IsDefault { get; set; }

    public int RepeatEvery { get; set; }

    public int? RepeatType { get; set; }

    public bool? ComplianceEnabled { get; set; }

    public bool ComplianceModifiable { get; set; }

    public bool? Notifications { get; set; }

    public bool NotificationsModifiable { get; set; }

    public virtual List<AreaRuleTranslation> AreaRuleTranslations { get; set; }
        = new();

    public virtual List<AreaRulePlanning> AreaRulesPlannings { get; set; }
        = new();

    public virtual AreaRuleInitialField AreaRuleInitialField { get; set; }

    public int SecondaryeFormId { get; set; }

    public string SecondaryeFormName { get; set; }

    public bool CreatedInGuide { get; set; }
}