// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Chemical permissions of one worker on one property (spec §8). WorkerId is the
/// SDK site id, the same id PropertyWorker.WorkerId holds. Admin implies every
/// flag; the flags are stored as set. Unique on (PropertyId, WorkerId): upsert.
/// </summary>
public class ChemicalWorkerPermission : PnBase
{
    public int PropertyId { get; set; }

    [ForeignKey("PropertyId")]
    public virtual Property Property { get; set; }

    public int WorkerId { get; set; }

    public bool View { get; set; }

    public bool Register { get; set; }

    public bool Remove { get; set; }

    public bool Stock { get; set; }

    public bool ManageLocations { get; set; }

    public bool Admin { get; set; }
}
