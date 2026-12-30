// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

/// <summary>State of File.DocumentDate. Persisted as int: never renumber.</summary>
public enum DocumentDateState
{
    /// <summary>No document date.</summary>
    None = 0,

    /// <summary>A date was suggested (hub) but no person has approved it ("Dato skal tjekkes").</summary>
    Suggested = 1,

    /// <summary>A person entered or approved the date.</summary>
    Approved = 2
}
