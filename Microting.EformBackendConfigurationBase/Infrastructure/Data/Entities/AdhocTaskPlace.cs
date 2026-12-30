// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

/// <summary>
/// Compliance (ny) R4: the shared area (<see cref="PropertyLocation"/>) of an Adhoc task made from Compliance (ny),
/// e.g. the control's area on a follow-up. At most one row per task. Adhoc's own areas (<see cref="AdhocArea"/>,
/// <see cref="AdhocTaskEntity.AreaId"/>) are not touched: a task without a row is a task as today.
/// </summary>
public class AdhocTaskPlace : PnBase
{
    public int AdhocTaskId { get; set; }

    public int PropertyLocationId { get; set; }
}
