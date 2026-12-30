// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Chemical settings of one property. Unique on PropertyId across all rows
/// (no WorkflowState filter): consumers upsert, never Create a second row.
/// </summary>
public class ChemicalPropertySettings : PnBase
{
    public int PropertyId { get; set; }

    [ForeignKey("PropertyId")]
    public virtual Property Property { get; set; }

    public bool StockEnabled { get; set; }

    /// <summary>Comma-separated, lower-case e-mail addresses for the weekly digest.</summary>
    public string DigestRecipients { get; set; }
}
