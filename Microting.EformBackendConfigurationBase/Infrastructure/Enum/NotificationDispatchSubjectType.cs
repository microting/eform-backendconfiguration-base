// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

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
