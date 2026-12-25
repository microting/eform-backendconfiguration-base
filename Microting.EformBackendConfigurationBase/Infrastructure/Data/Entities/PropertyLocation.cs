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

// A place on a property (a stable, a room or an outdoor area), shared by the modules switched on in
// Modules. Self-FK without cascade: places are soft-deleted. PropertyId is a loose key.
public class PropertyLocation : PnBase
{
    public int PropertyId { get; set; }

    public int? ParentId { get; set; }

    public virtual PropertyLocation Parent { get; set; }

    public PropertyLocationKind Kind { get; set; }

    [Required]
    [StringLength(250)]
    public string Name { get; set; }

    public int SortOrder { get; set; }

    [StringLength(32)]
    public string QrCode { get; set; }

    // The area's optional type (AreaTypes); a foreign key to AreaType (Restrict) with no navigation.
    public int? AreaTypeId { get; set; }

    // Set when the area is closed (Afslut); null while it is open. Nothing reads it yet.
    public DateTime? ClosedAt { get; set; }

    public int? ClosedByUserId { get; set; }

    public virtual ICollection<PropertyLocationModule> Modules { get; set; } = new List<PropertyLocationModule>();
}
