// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class AdhocTaskPhotoVersion : PnBase
{
    public int AdhocTaskPhotoId { get; set; }

    public int AdhocTaskId { get; set; }

    public int UploadedDataId { get; set; }

    public string ContentType { get; set; }

    public int? UploadedByWorkerId { get; set; }

    public int? UploadedByUserId { get; set; }
}
