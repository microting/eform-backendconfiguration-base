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

// One element of the Miljøtilsyn setup (E3) switched on for a property: a set row of the locked set on the
// Miljøtilsyn rollout, for the property itself (LocationKey 0, PropertyLocationId null) or for one stall section
// (LocationKey = PropertyLocationId). A live row means "on". ControlTemplateId null means "as for all"; NoTemplate
// means no control is made here. PropertyId and ControlTemplateId are loose keys. One row per (rollout, property,
// set row, place), removed rows included: a caller revives a removed row.
public class ControlSetupElement : PnBase
{
    public int ControlRolloutId { get; set; }

    public int PropertyId { get; set; }

    public int ControlSetTemplateId { get; set; }

    public int? PropertyLocationId { get; set; }

    public int LocationKey { get; set; }

    public int? ControlTemplateId { get; set; }

    public bool NoTemplate { get; set; }
}
