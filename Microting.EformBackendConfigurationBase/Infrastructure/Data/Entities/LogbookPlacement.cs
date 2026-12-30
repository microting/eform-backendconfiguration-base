// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

/// <summary>
/// Compliance (ny) logbooks (L2): "this logbook is on this property". One row per (ControlTemplateId, PropertyId)
/// over all rows: removing a placement soft-deletes the row and placing it again revives it. Every id is a loose key.
/// </summary>
public class LogbookPlacement : PnBase
{
    public int ControlTemplateId { get; set; }

    public int PropertyId { get; set; }
}
