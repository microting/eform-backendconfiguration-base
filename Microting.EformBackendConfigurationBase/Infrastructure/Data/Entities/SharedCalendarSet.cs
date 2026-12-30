// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

// A control set chosen for a property's show-only calendar, kept per property (not on the link), so a new link
// keeps the choice. One row per (PropertyId, ControlSetId); a removed choice is soft-deleted and revived. Loose keys.
public class SharedCalendarSet : PnBase
{
    public int PropertyId { get; set; }

    public int ControlSetId { get; set; }
}
