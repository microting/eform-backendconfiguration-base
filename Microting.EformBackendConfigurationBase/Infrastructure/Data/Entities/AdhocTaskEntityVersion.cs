// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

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
