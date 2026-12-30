// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;

public class TailBiteRiskAssessmentVersion : PnBase
{
    public int OutbreakId { get; set; }
    public bool Water { get; set; }
    public bool Feed { get; set; }
    public bool ActivityMaterial { get; set; }
    public bool Climate { get; set; }
    public bool Health { get; set; }
    public bool Management { get; set; }
    public int AssessedBySiteId { get; set; }
    public DateTime AssessedAt { get; set; }
    public int TailBiteRiskAssessmentId { get; set; }
}
