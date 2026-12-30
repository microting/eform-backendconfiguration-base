// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;

// The unpublished edit of a compliance template, as JSON; at most one per template.
public class ControlTemplateDraft : PnBase
{
    public int ControlTemplateId { get; set; }

    [Required]
    public string ModelJson { get; set; }
}
