// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;


// An administrator's own points: the form (ControlTemplateId) added to one control (ForControlTemplateId)
// on one property and place (LocationKey as in ControlTaskLink). All three ids are loose keys.
public class ControlOwnPointForm : PnBase
{
    public int ControlTemplateId { get; set; }

    public int ForControlTemplateId { get; set; }

    public int PropertyId { get; set; }

    public int LocationKey { get; set; }
}
