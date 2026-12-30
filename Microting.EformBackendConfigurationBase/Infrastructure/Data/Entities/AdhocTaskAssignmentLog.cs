// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations.Schema;

// FromWorkerIdsJson/ToWorkerIdsJson store JSON int arrays (e.g. "[3,7]").
// A row is appended whenever CreateTask/UpdateTask changes the assignment set.
public class AdhocTaskAssignmentLog : PnBase
{
    public int AdhocTaskId { get; set; }

    [ForeignKey("AdhocTaskId")]
    public virtual AdhocTaskEntity AdhocTask { get; set; }

    public int ChangedByWorkerId { get; set; }

    public string FromWorkerIdsJson { get; set; }

    public string ToWorkerIdsJson { get; set; }
}
