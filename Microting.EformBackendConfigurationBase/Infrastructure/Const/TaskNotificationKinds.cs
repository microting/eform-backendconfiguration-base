// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Const;

/// <summary>
/// Values of TaskNotification.Kind. Add values, never change them.
/// </summary>
public static class TaskNotificationKinds
{
    /// <summary>A visible reminder shortly before a task's planned start.</summary>
    public const string TaskDue = "task_due";

    /// <summary>A reminder that a control (compliance check) is due.</summary>
    public const string ControlReminder = "control_reminder";
}
