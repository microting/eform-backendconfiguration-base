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
