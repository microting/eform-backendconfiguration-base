// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Const;

/// <summary>
/// Values of TaskChangeFeedEntry.Kind. Changed, Removed and Property are TaskChanged wire names;
/// Assignments maps to AssignmentsChanged. Add values, never change them; readers treat unknown
/// values as Changed.
/// </summary>
public static class TaskChangeKinds
{
    /// <summary>An occurrence was created or changed.</summary>
    public const string Changed = "changed";

    /// <summary>An occurrence, or the whole task when only the event id is set, is gone.</summary>
    public const string Removed = "removed";

    /// <summary>Anything in the property may have changed; no key.</summary>
    public const string Property = "property";

    /// <summary>The worker's property assignments or worker tags changed.</summary>
    public const string Assignments = "assignments";
}
