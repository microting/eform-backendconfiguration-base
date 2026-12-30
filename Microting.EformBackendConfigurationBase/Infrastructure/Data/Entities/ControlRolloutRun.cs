// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

// One run of a rollout, numbered per rollout, with the counts of what it did to the controls.
public class ControlRolloutRun : PnBase
{
    public int ControlRolloutId { get; set; }

    public int RunNumber { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime? FinishedAt { get; set; }

    public int New { get; set; }

    public int Changed { get; set; }

    public int Unchanged { get; set; }

    public int LeftOut { get; set; }

    public int Failed { get; set; }

    public string ErrorText { get; set; }
}
