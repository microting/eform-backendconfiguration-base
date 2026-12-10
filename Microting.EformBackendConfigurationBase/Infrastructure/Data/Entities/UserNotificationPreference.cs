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
