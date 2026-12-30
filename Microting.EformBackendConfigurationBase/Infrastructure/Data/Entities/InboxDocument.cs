// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Enum;

/// <summary>
/// One PDF received through the inbound mail hub. Created by the hub's "arrived"
/// call (Preparing / SenderPending), completed by "deliver" (Ready) or "failed",
/// and ends Filed or Rejected by a manager.
/// </summary>
public class InboxDocument : PnBase
{
    [Required]
    [StringLength(36)]
    public string HubDocumentId { get; set; }

    [Required]
    [StringLength(254)]
    public string FromAddress { get; set; }

    [StringLength(500)]
    public string Subject { get; set; }

    public DateTime ReceivedAt { get; set; }

    public DateTime? ReadyBy { get; set; }

    public DateTime? DeliveredAt { get; set; }

    [Required]
    [StringLength(250)]
    public string FileName { get; set; }

    public int? PageCount { get; set; }

    public long SizeBytes { get; set; }

    [StringLength(20)]
    public string SpfResult { get; set; }

    [StringLength(20)]
    public string DkimResult { get; set; }

    public InboxDocumentStatus Status { get; set; }

    [StringLength(500)]
    public string FailureReason { get; set; }

    public bool ReviewedByMicroting { get; set; }

    /// <summary>MD5 hex of the PDF; the storage object is "{Md5}.pdf" (same convention as Files).</summary>
    [StringLength(32)]
    public string Md5 { get; set; }

    public int? FiledFileId { get; set; }

    public DateTime? FiledAt { get; set; }

    public int? FiledByUserId { get; set; }

    public virtual ICollection<InboxSuggestion> Suggestions { get; set; } = new List<InboxSuggestion>();
}
