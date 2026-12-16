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
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Const;

// A compliance template: the SDK form (CheckListId, a loose key: the SDK is another database; 0 while the
// template is being created) plus what the SDK has no place for. Locked templates are Microting's and are
// matched by SourceKey; SourceTemplateId is the template a copy was made from.
public class ControlTemplate : PnBase
{
    public int CheckListId { get; set; }

    public int? ControlFolderId { get; set; }

    public virtual ControlFolder ControlFolder { get; set; }

    public ControlTemplateType Type { get; set; }

    public bool IsLocked { get; set; }

    [StringLength(100)]
    public string SourceKey { get; set; }

    public int? SourceVersion { get; set; }

    public int? SourceTemplateId { get; set; }

    public DateTime? PublishClaimedAt { get; set; }

    public virtual ICollection<ControlTemplateField> Fields { get; set; } = new List<ControlTemplateField>();
}
