// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// One device of a <see cref="NotificationDispatch"/> that Firebase rejected or that the send pruned.
/// Successes get no row. Append-only and not a <see cref="PnBase"/> (see NotificationDispatch).
/// <para>
/// The device is referenced by DeviceTokens.Id (no FK: the token row may change owner or be removed)
/// with a snapshot of what identifies it to a person. Never the FCM token itself.
/// </para>
/// </summary>
public class NotificationDispatchDeviceFailure
{
    public long Id { get; set; }

    public long NotificationDispatchId { get; set; }

    /// <summary>DeviceTokens.Id. Reference only, no FK.</summary>
    public int DeviceTokenId { get; set; }

    /// <summary>Snapshot of DeviceToken.Platform at send time.</summary>
    [StringLength(50)]
    public string Platform { get; set; }

    /// <summary>Snapshot of DeviceToken.AppVersion at send time.</summary>
    [StringLength(32)]
    public string AppVersion { get; set; }

    /// <summary>Snapshot of DeviceToken.DeviceModel at send time.</summary>
    [StringLength(128)]
    public string DeviceModel { get; set; }

    /// <summary>Snapshot of DeviceToken.OsVersion at send time.</summary>
    [StringLength(64)]
    public string OsVersion { get; set; }

    /// <summary>Kebab-case error code (e.g. <c>unregistered</c>). Never a token or message text.</summary>
    [Required]
    [StringLength(64)]
    public string ErrorCode { get; set; }

    /// <summary>The send soft-deleted this device's token.</summary>
    public bool Pruned { get; set; }
}
