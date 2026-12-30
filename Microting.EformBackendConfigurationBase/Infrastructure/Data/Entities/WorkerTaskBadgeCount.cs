// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

/// <summary>
/// The server's count of a worker's open tasks (overdue plus today), for the app-icon badge. One row
/// per worker (<see cref="SdkSiteId"/> is unique), updated in place and never deleted.
/// <para>
/// Deliberately NOT a <see cref="PnBase"/>: a single number rewritten on every recount, so
/// WorkflowState, Version, the user columns and a Versions table would only add write cost.
/// </para>
/// Every time is UTC.
/// </summary>
public class WorkerTaskBadgeCount
{
    public int Id { get; set; }

    /// <summary>SDK Site.Id of the worker.</summary>
    public int SdkSiteId { get; set; }

    /// <summary>Open tasks: overdue plus today, summed over every property the worker is on.</summary>
    public int OpenTaskCount { get; set; }

    /// <summary>When <see cref="OpenTaskCount"/> was computed. A reader treats an old count as unknown.</summary>
    public DateTime ComputedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
