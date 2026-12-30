// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

public class DriveWatchChannel : PnBase
{
    public int GoogleOAuthTokenId { get; set; }

    public virtual GoogleOAuthToken GoogleOAuthToken { get; set; }

    [StringLength(64)]
    public string ChannelId { get; set; } = "";

    [StringLength(64)]
    public string ResourceId { get; set; } = "";

    [StringLength(2048)]
    public string SignedToken { get; set; } = "";

    public DateTime ExpiresAt { get; set; }
}
