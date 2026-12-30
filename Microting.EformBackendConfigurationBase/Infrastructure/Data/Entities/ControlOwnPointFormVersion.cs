// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;


public class ControlOwnPointFormVersion : PnBase
{
    public int ControlOwnPointFormId { get; set; }

    public int ControlTemplateId { get; set; }

    public int ForControlTemplateId { get; set; }

    public int PropertyId { get; set; }

    public int LocationKey { get; set; }
}
