// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class GoogleOAuthToken : PnBase
{
    public int UserId { get; set; }

    [StringLength(255)]
    public string GoogleAccountEmail { get; set; } = "";

    [StringLength(2048)]
    public string EncryptedRefreshToken { get; set; } = "";

    public DateTime ConnectedAt { get; set; }

    public DateTime? LastUsedAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public virtual ICollection<AreaRulePlanningFile> AreaRulePlanningFiles { get; set; } = new List<AreaRulePlanningFile>();

    public virtual ICollection<DriveWatchChannel> DriveWatchChannels { get; set; } = new List<DriveWatchChannel>();
}
