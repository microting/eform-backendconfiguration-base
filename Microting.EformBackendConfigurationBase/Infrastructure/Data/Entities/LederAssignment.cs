// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

// The Leder flag of one worker, keyed by the SDK Sites.Id of its Medarbejdere row (D-L15); live while
// WorkflowState != Removed. Both unique indexes (SiteId, EformUserId) also cover removed rows, so a grant must find
// the row, set WorkflowState back to Created and call Update(); Create() over a revoked site throws
// DbUpdateException. New rows carry SiteId only. EformUserId is the legacy per-login key (D-L13): rows written before
// D-L15 keep it until the plugin converts them at startup (D-L19). No foreign keys: Sites and AspNetUsers live in
// other databases.
public class LederAssignment : PnBase
{
    public int? SiteId { get; set; }

    public int? EformUserId { get; set; }
}
