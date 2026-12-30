// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

public class AdhocTaskComment : PnBase
{
    public int AdhocTaskId { get; set; }

    [ForeignKey("AdhocTaskId")]
    public virtual AdhocTaskEntity AdhocTask { get; set; }

    public int AuthorWorkerId { get; set; }

    public string Text { get; set; }

    // Adhoc M6: who wrote it (a worker, or a web user without a site) and the idempotency key.
    public AdhocActorKind AuthorKind { get; set; }

    public int? AuthorUserId { get; set; }

    [StringLength(250)]
    public string AuthorName { get; set; }

    [StringLength(64)]
    public string ClientRequestId { get; set; }
}
