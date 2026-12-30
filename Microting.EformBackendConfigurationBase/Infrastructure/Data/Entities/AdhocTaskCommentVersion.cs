// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Enum;

public class AdhocTaskCommentVersion : PnBase
{
    public int AdhocTaskCommentId { get; set; }

    public int AdhocTaskId { get; set; }

    public int AuthorWorkerId { get; set; }

    public string Text { get; set; }

    public AdhocActorKind AuthorKind { get; set; }

    public int? AuthorUserId { get; set; }

    public string AuthorName { get; set; }

    public string ClientRequestId { get; set; }
}
