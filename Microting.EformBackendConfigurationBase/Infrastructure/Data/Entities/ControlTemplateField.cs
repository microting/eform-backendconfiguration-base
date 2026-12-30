// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

// The stable key of one SDK field (FieldId, a loose key) within a template, unique per template.
// SourceFieldKey is the field in the source template of a copy; RetiredInVersion marks a field dropped by a
// later version of a locked template.
public class ControlTemplateField : PnBase
{
    public int ControlTemplateId { get; set; }

    public virtual ControlTemplate ControlTemplate { get; set; }

    public int FieldId { get; set; }

    [Required]
    [StringLength(100)]
    public string FieldKey { get; set; }

    [StringLength(100)]
    public string SourceFieldKey { get; set; }

    public int? RetiredInVersion { get; set; }
}
