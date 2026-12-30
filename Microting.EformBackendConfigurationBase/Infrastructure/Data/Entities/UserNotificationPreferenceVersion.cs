// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Enum;

// PnBase.MapVersion copies UserNotificationPreference into this type BY PROPERTY NAME: keep the names in step.
public class UserNotificationPreferenceVersion : PnBase
{
    public int UserNotificationPreferenceId { get; set; }

    public int? SdkSiteId { get; set; }

    public string AppId { get; set; }

    public int? EformUserId { get; set; }

    public bool QuietHoursEnabled { get; set; }

    public int QuietStartMinutes { get; set; }

    public int QuietEndMinutes { get; set; }

    public bool NewTaskEnabled { get; set; }

    public bool CommentEnabled { get; set; }

    public bool CompletedEnabled { get; set; }

    public bool OverdueEnabled { get; set; }

    public bool GpsOnCompletion { get; set; }

    public AdhocEmailMode EmailMode { get; set; }
}
