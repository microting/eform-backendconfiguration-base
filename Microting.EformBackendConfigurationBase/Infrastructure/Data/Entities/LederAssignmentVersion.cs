// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

// PnBase.MapVersion copies LederAssignment into this type BY PROPERTY NAME via
// reflection, and swallows the failure per property. A name that does not
// match here is silently dropped from the snapshot, with nothing logged - so
// these names must track LederAssignment's exactly.
public class LederAssignmentVersion : PnBase
{
    public int LederAssignmentId { get; set; }

    public int? SiteId { get; set; }

    public int? EformUserId { get; set; }
}
