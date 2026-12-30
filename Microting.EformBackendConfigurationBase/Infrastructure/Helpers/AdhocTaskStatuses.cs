// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Helpers;

using System;
using Enum;

/// <summary>
/// AdhocTasks.Status and the legacy Completed/Archived booleans, which old clients still read and
/// which are written in sync while they exist (spec §4.2, §5.3).
/// </summary>
public static class AdhocTaskStatuses
{
    /// <summary>The status for legacy flags; the AddAdhocM6Schema backfill rule.</summary>
    public static AdhocTaskStatus FromLegacyFlags(bool completed, bool archived)
    {
        if (archived)
        {
            return AdhocTaskStatus.Archived;
        }

        return completed ? AdhocTaskStatus.Done : AdhocTaskStatus.New;
    }

    /// <summary>Completed = Done, or Archived after it was completed.</summary>
    public static bool CompletedFlag(AdhocTaskStatus status, DateTime? completedAt) =>
        status == AdhocTaskStatus.Done || (status == AdhocTaskStatus.Archived && completedAt.HasValue);

    /// <summary>Archived = Archived.</summary>
    public static bool ArchivedFlag(AdhocTaskStatus status) => status == AdhocTaskStatus.Archived;
}
