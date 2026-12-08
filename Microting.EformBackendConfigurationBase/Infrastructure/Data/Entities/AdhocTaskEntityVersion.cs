/*
The MIT License (MIT)

Copyright (c) 2007 - 2022 Microting A/S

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
using Enum;

public class AdhocTaskEntityVersion : PnBase
{
    public int AdhocTaskEntityId { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public bool Urgent { get; set; }

    public int PropertyId { get; set; }

    public int? AreaId { get; set; }

    public DateTime? VisibleFrom { get; set; }

    public DateTime? Deadline { get; set; }

    public bool VisibleReminder { get; set; }

    public bool DeadlineReminder { get; set; }

    public int DeadlineReminderRepeat { get; set; }

    public int VisibleReminderTimeMinutes { get; set; } = 480;

    public int DeadlineReminderTimeMinutes { get; set; } = 480;

    public int ExecutionRule { get; set; }

    public int CreatedByWorkerId { get; set; }

    public bool Completed { get; set; }

    public int? CompletedByWorkerId { get; set; }

    public DateTime? CompletedAt { get; set; }

    public bool Archived { get; set; }

    public DateTime? ArchivedAt { get; set; }

    public DateTime? LastVisibleReminderSentAt { get; set; }

    public DateTime? LastDeadlineReminderSentAt { get; set; }

    public AdhocTaskStatus Status { get; set; } = AdhocTaskStatus.New;

    public int? FolderId { get; set; }

    public AdhocTaskSource Source { get; set; }

    public string SourceRef { get; set; }

    public AdhocActorKind CreatedByKind { get; set; }

    public int? CreatedByEformUserId { get; set; }

    public string CreatedByName { get; set; }

    public DateOnly? DeadlineDate { get; set; }

    public int? DeadlineTimeMinutes { get; set; }

    public int EditVersion { get; set; }

    public string ClientRequestId { get; set; }

    public AdhocActorKind CompletedByKind { get; set; }

    public int? CompletedByUserId { get; set; }

    public string CompletedByName { get; set; }

    public DateTime? PurgeAfter { get; set; }
}
