// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Const;

public class ControlSetTemplateVersion : PnBase
{
    public int ControlSetTemplateId { get; set; }

    public int ControlSetId { get; set; }

    public int ControlTemplateId { get; set; }

    public int SortOrder { get; set; }

    public ControlAppliesTo AppliesTo { get; set; }

    public int? FallbackRepeatType { get; set; }

    public int? FallbackRepeatEvery { get; set; }

    public int? AddedInVersion { get; set; }
}
