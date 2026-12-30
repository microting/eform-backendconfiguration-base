// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Const;

// One compliance template in a control set, and where it applies. The Fallback* rhythm (a RepeatType
// value and its every) is used when the template's fields set no rhythm. AddedInVersion is the locked set version
// that added the row (null for own sets and rows published before it existed).
public class ControlSetTemplate : PnBase
{
    public int ControlSetId { get; set; }

    public int ControlTemplateId { get; set; }

    public int SortOrder { get; set; }

    public ControlAppliesTo AppliesTo { get; set; }

    public int? FallbackRepeatType { get; set; }

    public int? FallbackRepeatEvery { get; set; }

    public int? AddedInVersion { get; set; }
}
