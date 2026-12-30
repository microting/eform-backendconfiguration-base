// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

public class AreaProperty : PnBase
{
    public int PropertyId { get; set; }

    [ForeignKey("PropertyId")]
    public virtual Property Property { get; set; }

    public int AreaId { get; set; }

    [ForeignKey("AreaId")]
    public virtual Area Area { get; set; }

    public bool Checked { get; set; }

    public int GroupMicrotingUuid { get; set; }

    public virtual List<ProperyAreaFolder> ProperyAreaFolders { get; set; }
        = new ();
}