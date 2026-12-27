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

// PnBase.MapVersion copies LogbookEntry into this type by property name; the names must match.
public class LogbookEntryVersion : PnBase
{
    public int LogbookEntryId { get; set; }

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
