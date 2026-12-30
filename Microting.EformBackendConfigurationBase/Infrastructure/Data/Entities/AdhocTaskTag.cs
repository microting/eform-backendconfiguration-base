// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations.Schema;

// Join row for AdhocTask <-> AdhocTag (tagIds[] on the Dart AdhocTask).
public class AdhocTaskTag : PnBase
{
    public int AdhocTaskId { get; set; }

    [ForeignKey("AdhocTaskId")]
    public virtual AdhocTaskEntity AdhocTask { get; set; }

    public int AdhocTagId { get; set; }

    [ForeignKey("AdhocTagId")]
    public virtual AdhocTag AdhocTag { get; set; }
}
