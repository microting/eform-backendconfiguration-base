// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;

public class AreaRulePlanningFile : PnBase
{
    public int AreaRulePlanningId { get; set; }

    public virtual AreaRulePlanning AreaRulePlanning { get; set; }

    /// <summary>FK to SDK UploadedData.Id (cross-DB reference, no FK constraint enforced).</summary>
    public int UploadedDataId { get; set; }

    [StringLength(255)]
    public string OriginalFileName { get; set; } = "";

    [StringLength(50)]
    public string MimeType { get; set; } = "";

    public long SizeBytes { get; set; }

    [StringLength(64)]
    public string? DriveFileId { get; set; }

    public DateTime? DriveModifiedTime { get; set; }

    public int? GoogleOAuthTokenId { get; set; }

    public virtual GoogleOAuthToken? GoogleOAuthToken { get; set; }
}
