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

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

/// <summary>
/// What NotificationDispatches.SubjectId points at, stored as tinyint unsigned (null when the push is
/// about no single entity, e.g. a chemical summary, which has PropertyId only). The numbers are
/// persisted: never renumber or reuse a value; add new types at the end. 0 is deliberately unused.
/// <para>
/// A task reminder needs none: it already has TaskNotificationId and AreaRulePlanningId.
/// </para>
/// </summary>
public enum NotificationDispatchSubjectType : byte
{
    /// <summary>TailBiteOutbreaks.Id (outbreak alert).</summary>
    TailBiteOutbreak = 1,

    /// <summary>TailBiteAssessmentActions.Id (daily follow-up reminder).</summary>
    TailBiteAssessmentAction = 2,

    /// <summary>AdhocTasks.Id (adhoc task reminder).</summary>
    AdhocTask = 3,

    /// <summary>ChemicalPlacements.Id (alert for one product).</summary>
    ChemicalPlacement = 4
}
