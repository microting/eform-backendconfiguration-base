// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Enum;

// PnBase.MapVersion copies WorkerGroupSetting into this type by property name; the names must match.
public class WorkerGroupSettingVersion : PnBase
{
    public int WorkerGroupSettingId { get; set; }

    public int TagId { get; set; }

    public string Description { get; set; }

    public WorkerGroupKind Kind { get; set; }
}
