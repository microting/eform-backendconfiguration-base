// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

/// <summary>Why a ChemicalPlacement was closed (flutter-chemistry spec §5.1).</summary>
public enum ChemicalRemovalReasonEnum
{
    Used = 1,
    Disposed = 2,
    Moved = 3
}

public enum ChemicalStockEntryKindEnum
{
    Received = 1,
    Consumed = 2,
    Adjusted = 3,
    MovedOut = 4,
    MovedIn = 5
}

public enum ChemicalStockUnitEnum
{
    L = 1,
    Kg = 2
}

public enum ChemicalAlertThresholdEnum
{
    SixMonths = 1,
    OneMonth = 2,
    Passed = 3,
    StatusChanged = 4
}

public enum ChemicalDeadlineKindEnum
{
    UseAndPossession = 1,
    Sales = 2
}

public enum ChemicalAlertChannelEnum
{
    Push = 1,
    Email = 2
}
