// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using Enum;
using Helpers;

// One person's notification preferences (Adhoc M6 phase 4). Exactly one key is set: a worker site
// (SdkSiteId + AppId, written from the app through SetUserPrefs) or a web user (EformUserId, written
// from the web). A person without a row gets UserNotificationPreferenceDefaults; the property
// initialisers and the database column defaults are those same constants.
//
// Both unique indexes are unfiltered (removed rows count), as DeviceToken and LederAssignment: consumers
// upsert, reviving a removed row with WorkflowState = Created and Update(). Unique indexes allow many NULLs.
// Minutes are tenant wall clock (AdhocTimeZone), 0-1439; start == end is an empty window.
public class UserNotificationPreference : PnBase
{
    public int? SdkSiteId { get; set; }

    // "adhoc" | "eform", set together with SdkSiteId; null on a web-user row.
    [StringLength(32)]
    public string AppId { get; set; }

    public int? EformUserId { get; set; }

    public bool QuietHoursEnabled { get; set; } = UserNotificationPreferenceDefaults.QuietHoursEnabled;

    public int QuietStartMinutes { get; set; } = UserNotificationPreferenceDefaults.QuietStartMinutes;

    public int QuietEndMinutes { get; set; } = UserNotificationPreferenceDefaults.QuietEndMinutes;

    public bool NewTaskEnabled { get; set; } = UserNotificationPreferenceDefaults.NewTaskEnabled;

    public bool CommentEnabled { get; set; } = UserNotificationPreferenceDefaults.CommentEnabled;

    public bool CompletedEnabled { get; set; } = UserNotificationPreferenceDefaults.CompletedEnabled;

    public bool OverdueEnabled { get; set; } = UserNotificationPreferenceDefaults.OverdueEnabled;

    public bool GpsOnCompletion { get; set; } = UserNotificationPreferenceDefaults.GpsOnCompletion;

    public AdhocEmailMode EmailMode { get; set; } = UserNotificationPreferenceDefaults.EmailMode;
}
