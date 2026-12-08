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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

// The history of a task (spec §14). Append-only, so no Version table. OccurredAt is UTC.
// PayloadJson is camelCase JSON whose shape depends on Type (spec §4.4).
public class AdhocTaskEvent : PnBase
{
    public int AdhocTaskId { get; set; }

    [ForeignKey("AdhocTaskId")]
    public virtual AdhocTaskEntity AdhocTask { get; set; }

    public AdhocEventType Type { get; set; }

    public AdhocActorKind ActorKind { get; set; }

    public int? ActorSiteId { get; set; }

    public int? ActorUserId { get; set; }

    [StringLength(250)]
    public string ActorName { get; set; }

    public DateTime OccurredAt { get; set; }

    public AdhocChannel Channel { get; set; }

    public string PayloadJson { get; set; }

    // Idempotency key of the app op that wrote the event; unique per task, NULLs allowed.
    [StringLength(64)]
    public string ClientRequestId { get; set; }

    // Reserved for phase 4.
    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public double? AccuracyMeters { get; set; }
}
