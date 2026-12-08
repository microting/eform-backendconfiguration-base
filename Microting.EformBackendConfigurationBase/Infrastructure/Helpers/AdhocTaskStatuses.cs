/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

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
