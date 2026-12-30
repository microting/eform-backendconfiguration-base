// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Enum;

// The Compliance (ny) settings of one worker group, keyed by the SDK Tags.Id (unique, unfiltered). No foreign key:
// Tags lives in the SDK database. Description is the group's Ansvarsområde.
public class WorkerGroupSetting : PnBase
{
    public int TagId { get; set; }

    public string Description { get; set; }

    public WorkerGroupKind Kind { get; set; }
}
