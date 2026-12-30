// Copyright (c) 2007 - 2023 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using eFormApi.BasePn.Infrastructure.Database.Base;

public class UploadedDataVersion : BaseEntity
{
	public int FileId { get; set; }
        
	[StringLength(255)]
	public string Checksum { get; set; }

	[StringLength(255)]
	public string Extension { get; set; }

	[StringLength(255)]
	public string UploaderType { get; set; }

	[StringLength(255)]
	public string FileLocation { get; set; }

	[StringLength(255)]
	public string FileName { get; set; }

	[ForeignKey("UploadedData")]
	public int UploadedDataId { get; set; }
}