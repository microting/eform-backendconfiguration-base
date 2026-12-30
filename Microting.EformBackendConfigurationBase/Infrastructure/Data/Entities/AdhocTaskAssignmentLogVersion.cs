// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class AdhocTaskAssignmentLogVersion : PnBase
{
    public int AdhocTaskAssignmentLogId { get; set; }

    public int AdhocTaskId { get; set; }

    public int ChangedByWorkerId { get; set; }

    public string FromWorkerIdsJson { get; set; }

    public string ToWorkerIdsJson { get; set; }
}
