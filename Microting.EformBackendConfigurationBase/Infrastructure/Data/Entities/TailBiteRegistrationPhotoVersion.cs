// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

public class TailBiteRegistrationPhotoVersion : PnBase
{
    public Guid PhotoUuid { get; set; }
    public int PropertyId { get; set; }
    public int UploadedBySiteId { get; set; }
    public Guid RegistrationClientUuid { get; set; }
    public int SdkUploadedDataId { get; set; }
    public int TailBiteRegistrationPhotoId { get; set; }
}
