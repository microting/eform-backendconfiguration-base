/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations;
using Const;

/// <summary>
/// Compliance (ny) logbooks (L2): one registration in a logbook. ClientKey is the app's entry UUID, the idempotency
/// key of every entry RPC. MicrotingSdkCaseId is the local SDK case (0 until made). ControlTemplateId and PropertyId
/// are copied from the placement and CheckListId from the case, so Status and the reports need neither the
/// placement nor the SDK database. Every id is a loose key.
/// </summary>
public class LogbookEntry : PnBase
{
    [Required]
    [StringLength(64)]
    public string ClientKey { get; set; }

    public int ControlTemplateId { get; set; }

    public int LogbookPlacementId { get; set; }

    public int PropertyId { get; set; }

    public int SdkSiteId { get; set; }

    public int MicrotingSdkCaseId { get; set; }

    public int CheckListId { get; set; }

    public LogbookEntryState State { get; set; }

    public DateTime? ClientCreatedAt { get; set; }

    public DateTime? SubmittedAt { get; set; }
}
