// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class ChemicalWorkerPermissionVersion : PnBase
{
    public int ChemicalWorkerPermissionId { get; set; }
    public int PropertyId { get; set; }
    public int WorkerId { get; set; }
    public bool View { get; set; }
    public bool Register { get; set; }
    public bool Remove { get; set; }
    public bool Stock { get; set; }
    public bool ManageLocations { get; set; }
    public bool Admin { get; set; }
}
