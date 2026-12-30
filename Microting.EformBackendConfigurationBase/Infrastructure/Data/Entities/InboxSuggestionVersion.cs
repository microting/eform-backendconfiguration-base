// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

public class InboxSuggestionVersion : PnBase
{
    public int InboxDocumentId { get; set; }
    public InboxSuggestionKind Kind { get; set; }
    public int TargetId { get; set; }

    [Column(TypeName = "date")]
    public DateTime? TargetDate { get; set; }

    public InboxSuggestionSource Source { get; set; }
    public double Confidence { get; set; }
    public string Evidence { get; set; }
    public int? Page { get; set; }
    public string Reason { get; set; }
    public bool? Accepted { get; set; }

    [ForeignKey("InboxSuggestion")]
    public int InboxSuggestionId { get; set; }
}
