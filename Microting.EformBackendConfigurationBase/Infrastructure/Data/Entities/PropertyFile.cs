// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

public class PropertyFile: PnBase
{
	public int PropertyId { get; set; }

	public virtual Property Property { get; set; }

	public int FileId { get; set; }

	public virtual File File { get; set; }
}