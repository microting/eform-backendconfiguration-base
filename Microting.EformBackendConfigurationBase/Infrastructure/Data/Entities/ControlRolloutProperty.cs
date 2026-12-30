// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;


// A property a rollout covers, with its own worker group or null for the rollout's default. PropertyId
// is a loose key. SeenRunNumber is the run whose change marks the admin marked as seen (null: none).
public class ControlRolloutProperty : PnBase
{
    public int ControlRolloutId { get; set; }

    public int PropertyId { get; set; }

    public int? WorkerTagId { get; set; }

    public int? SeenRunNumber { get; set; }
}
