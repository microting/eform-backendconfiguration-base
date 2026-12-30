// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

public enum InboxDocumentStatus
{
    Preparing = 0,
    SenderPending = 1,
    Ready = 2,
    Failed = 3,
    Filed = 4,
    Rejected = 5
}
