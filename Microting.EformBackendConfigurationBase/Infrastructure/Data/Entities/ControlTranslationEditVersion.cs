// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Const;

public class ControlTranslationEditVersion : PnBase
{
    public int ControlTranslationEditId { get; set; }

    public int ControlTemplateId { get; set; }

    public int LanguageId { get; set; }

    public ControlTextKind TextKind { get; set; }

    public int SubjectId { get; set; }
}
