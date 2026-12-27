/*
The MIT License (MIT)

Copyright (c) 2007 - 2026 Microting A/S

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/

namespace Microting.EformBackendConfigurationBase.Infrastructure.Const;

// The compliance template enums, stored as int. They live here and not under Infrastructure.Data.Entities:
// PnBase.MapVersion skips every property whose type is in that namespace, so an enum there would never reach
// the *Versions row. The numbers are persisted: never renumber or reuse a value; add new values at the end.

/// <summary>Kind of a compliance template. Only ScheduledControl can be created in part 2.</summary>
public enum ControlTemplateType
{
    /// <summary>"Planlagt kontrol".</summary>
    ScheduledControl = 1,

    /// <summary>"Logbog".</summary>
    Logbook = 2,

    /// <summary>"eBoard-opgave".</summary>
    BoardTask = 3
}

/// <summary>When a field rule fires. ConditionValue holds an option key or an invariant number.</summary>
public enum FieldRuleCondition
{
    Equals = 1,
    NotEquals = 2,
    BelowMin = 3,
    AboveMax = 4,
    OutsideLimits = 5,

    // Rules 4c (C1): limit operators. ConditionValue holds the invariant number. Written only by the C1 limit editor.
    LessThan = 6,
    LessOrEqual = 7,
    GreaterThan = 8,
    GreaterOrEqual = 9
}

/// <summary>What a field rule does when it fires. ActionValue holds days.</summary>
public enum FieldRuleAction
{
    RequirePhoto = 1,
    RequireComment = 2,
    CreateFollowUp = 3,
    SendReminder = 4
}

/// <summary>
/// Which text a ControlTranslationEdit marks as manually edited. SubjectId is the CheckListId for the template
/// texts, the FieldId for the field texts and the FieldOptionId for option texts.
/// </summary>
public enum ControlTextKind
{
    TemplateName = 1,
    TemplateDescription = 2,
    FieldLabel = 3,
    FieldDescription = 4,
    OptionText = 5
}
