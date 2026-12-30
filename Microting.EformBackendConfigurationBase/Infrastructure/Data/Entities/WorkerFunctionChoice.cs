// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

/// <summary>
/// Compliance (ny) R17b: a worker's own choice for one writable function, stored only where it differs from the
/// standard of the worker's role (<see cref="WorkerRole"/>). Keyed by the SDK Sites.Id like
/// <see cref="WorkerProfile"/>; no foreign key, the SDK lives in another database. A worker without a row for a
/// function follows the role's standard. The unique index (SiteId, Function) is unfiltered: a removed row keeps its
/// key, so a caller revives it instead of creating a second one.
/// </summary>
public class WorkerFunctionChoice : PnBase
{
    public int SiteId { get; set; }

    // The plugin's function key (WorkerFunctionNames: "adhoc", "archive", "chemical").
    [Required]
    [StringLength(32)]
    public string Function { get; set; }

    public bool Enabled { get; set; }
}
