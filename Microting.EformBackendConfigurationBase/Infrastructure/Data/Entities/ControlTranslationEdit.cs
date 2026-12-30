// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Entities;

using Const;

// A live row marks one text of a template, in one language, as manually edited, so the translation filler
// leaves it alone. SubjectId is the CheckListId, FieldId or FieldOptionId (loose keys), as TextKind says.
public class ControlTranslationEdit : PnBase
{
    public int ControlTemplateId { get; set; }

    public virtual ControlTemplate ControlTemplate { get; set; }

    public int LanguageId { get; set; }

    public ControlTextKind TextKind { get; set; }

    public int SubjectId { get; set; }
}
