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

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Compliance (ny) R17b: a worker's own choice for one writable function, stored only where it differs from the
/// standard of the worker's role (<see cref="WorkerRole"/>). Keyed by the SDK Sites.Id like
/// <see cref="WorkerProfile"/>; no foreign key, the SDK lives in another database. A worker without a row for a
/// function follows the role's standard. The unique index (SiteId, Function) is unfiltered: a removed row keeps its
/// key, so a caller revives it instead of creating a second one.
/// </summary>
public class WorkerFunctionChoice : PnBase
{
    public int SiteId { get; set; }

    // The plugin's function key (WorkerFunctionNames: "adhoc", "archive", "chemical").
    [Required]
    [StringLength(32)]
    public string Function { get; set; }

    public bool Enabled { get; set; }
}
