// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

public class ControlTemplateFieldVersion : PnBase
{
    public int ControlTemplateFieldId { get; set; }

    public int ControlTemplateId { get; set; }

    public int FieldId { get; set; }

    [Required]
    [StringLength(100)]
    public string FieldKey { get; set; }

    [StringLength(100)]
    public string SourceFieldKey { get; set; }

    public int? RetiredInVersion { get; set; }
}
