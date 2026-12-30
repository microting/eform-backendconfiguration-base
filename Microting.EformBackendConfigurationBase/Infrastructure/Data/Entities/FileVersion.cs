// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

public class FileVersion: PnBase
{
	public string FileName { get; set; }

	[ForeignKey("File")]
	public int FileId { get; set; }

	// Nullable and without FK: history may point at a folder that was deleted later.
	public int? FolderId { get; set; }

	[Column(TypeName = "date")]
	public DateTime? DocumentDate { get; set; }

	public DocumentDateState DocumentDateState { get; set; }

	public bool OwnAccess { get; set; }
}