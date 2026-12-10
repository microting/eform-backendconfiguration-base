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
using Enum;

/// <summary>
/// Silent data pushes (<see cref="NotificationDispatchKind.CalendarChangeSilent"/>), counted per UTC
/// day, worker site, kind and app instead of one row per send: there are many and they show nothing.
/// Incremented in place by <see cref="Helpers.NotificationSendLog"/>; physically deleted after one
/// year (see <see cref="NotificationDispatch"/>). Not a <see cref="PnBase"/>.
/// </summary>
public class SilentPushDailyCount
{
    public long Id { get; set; }

    /// <summary>The UTC day the pushes were sent.</summary>
    public DateOnly DayUtc { get; set; }

    public int SdkSiteId { get; set; }

    public NotificationDispatchKind Kind { get; set; }

    [Required]
    [StringLength(32)]
    public string AppId { get; set; }

    /// <summary>Sends counted in this row.</summary>
    public int DispatchCount { get; set; }

    public int DeviceCount { get; set; }

    public int SuccessCount { get; set; }

    public int FailureCount { get; set; }

    public int PrunedCount { get; set; }

    /// <summary>The last increment (UTC).</summary>
    public DateTime UpdatedAtUtc { get; set; }
}
