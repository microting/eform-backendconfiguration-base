// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using Enum;

public class File : PnBase
{
	public string FileName { get; set; }

	public virtual List<PropertyFile> PropertyFiles { get; set; }
		= new ();

	public virtual UploadedData UploadedData { get; set; }

	public virtual List<FileTags> FileTags { get; set; }
		= new List<FileTags>();

	/// <summary>The archive folder; null means the default folder (resolved by IsDefault).</summary>
	public int? FolderId { get; set; }

	public virtual ArchiveFolder Folder { get; set; }

	[Column(TypeName = "date")]
	public DateTime? DocumentDate { get; set; }

	public DocumentDateState DocumentDateState { get; set; }

	/// <summary>True: ReadTags decide who reads the file, not the folder's.</summary>
	public bool OwnAccess { get; set; }

	public virtual List<FileReadTag> ReadTags { get; set; } = new();
}