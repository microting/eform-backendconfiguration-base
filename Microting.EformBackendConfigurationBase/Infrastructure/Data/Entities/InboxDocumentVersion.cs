// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

public class InboxDocumentVersion : PnBase
{
    public string HubDocumentId { get; set; }
    public string FromAddress { get; set; }
    public string Subject { get; set; }
    public DateTime ReceivedAt { get; set; }
    public DateTime? ReadyBy { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public string FileName { get; set; }
    public int? PageCount { get; set; }
    public long SizeBytes { get; set; }
    public string SpfResult { get; set; }
    public string DkimResult { get; set; }
    public InboxDocumentStatus Status { get; set; }
    public string FailureReason { get; set; }
    public bool ReviewedByMicroting { get; set; }
    public string Md5 { get; set; }
    public int? FiledFileId { get; set; }
    public DateTime? FiledAt { get; set; }
    public int? FiledByUserId { get; set; }

    [ForeignKey("InboxDocument")]
    public int InboxDocumentId { get; set; }
}
