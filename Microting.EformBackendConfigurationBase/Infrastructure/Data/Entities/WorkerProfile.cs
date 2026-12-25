/*
The MIT License (MIT)

Copyright (c) 2007 - 2022 Microting A/S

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

// The Compliance (ny) Medarbejdere fields of one worker (N4, M7), keyed by the SDK Sites.Id like LederAssignment.
// No foreign key to Sites: the SDK lives in another database. The unique indexes on SiteId and Initials are
// unfiltered, so removed and resigned workers keep theirs (initials are never reused). Read only by the new view.
public class WorkerProfile : PnBase
{
    public int SiteId { get; set; }

    // The worker's role (WorkerRoles); grants nothing in v1 (M1).
    public int? RoleId { get; set; }

    // Nullable: required on Opret only (HIRE); workers made on the old page have none.
    public DateOnly? HireDate { get; set; }

    // The 48-hour rule's reference period, 4 or 12; stored only (X2).
    public int? ReferencePeriodMonths { get; set; }

    // One of the five resign reasons; ResignReasonText holds the free text for "Andet".
    public short? ResignReason { get; set; }

    public string ResignReasonText { get; set; }

    [StringLength(3)]
    public string Initials { get; set; }

    public string PhotoKey { get; set; }
}
