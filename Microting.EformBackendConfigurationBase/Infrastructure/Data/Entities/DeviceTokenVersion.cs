// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

// PnBase.MapVersion copies DeviceToken into this type BY PROPERTY NAME via
// reflection, and swallows the failure per property. A name that does not
// match here is silently dropped from the snapshot, with nothing logged - so
// these names must track DeviceToken's exactly.
public class DeviceTokenVersion : PnBase
{
    public int DeviceTokenId { get; set; }

    public string AppId { get; set; }

    public string InstallationId { get; set; }

    public string FcmToken { get; set; }

    public int SdkSiteId { get; set; }

    public string Platform { get; set; }

    public string AppVersion { get; set; }

    public string AppBuild { get; set; }

    public string DeviceModel { get; set; }

    public string DeviceManufacturer { get; set; }

    public string OsVersion { get; set; }

    public DateTime? LastSeenAt { get; set; }

    public bool TaskReminders { get; set; }

    public bool AppBadge { get; set; }
}
