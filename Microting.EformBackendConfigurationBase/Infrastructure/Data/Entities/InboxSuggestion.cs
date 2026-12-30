// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

public class InboxSuggestion : PnBase
{
    public int InboxDocumentId { get; set; }

    public virtual InboxDocument InboxDocument { get; set; }

    public InboxSuggestionKind Kind { get; set; }

    /// <summary>
    /// Property.Id when Kind = Property, FileTag.Id when Kind = Tag, ArchiveFolder.Id when Kind = Folder,
    /// 0 when Kind = DocumentDate (the value is in TargetDate).
    /// </summary>
    public int TargetId { get; set; }

    /// <summary>The suggested document date when Kind = DocumentDate; otherwise null.</summary>
    [Column(TypeName = "date")]
    public DateTime? TargetDate { get; set; }

    public InboxSuggestionSource Source { get; set; }

    /// <summary>0..1.</summary>
    public double Confidence { get; set; }

    [StringLength(250)]
    public string Evidence { get; set; }

    public int? Page { get; set; }

    [StringLength(500)]
    public string Reason { get; set; }

    /// <summary>Null until the document is filed; then whether the manager kept it.</summary>
    public bool? Accepted { get; set; }
}
