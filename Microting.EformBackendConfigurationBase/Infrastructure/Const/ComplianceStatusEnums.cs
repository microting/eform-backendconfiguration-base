// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Const;

// The compliance status enums, stored as int. They live here and not under Infrastructure.Data.Entities:
// PnBase.MapVersion skips every property whose type is in that namespace, so an enum there would never reach the
// *Versions row. The numbers are persisted: never renumber or reuse a value; add new values at the end.

/// <summary>Who recorded a ControlRuleHit: the app, from an answer, or the office, from a registration.</summary>
public enum ControlHitSource
{
    App = 1,
    Office = 2
}
