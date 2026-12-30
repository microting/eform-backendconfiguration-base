// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Enum;

/// <summary>
/// The process that sent a logged push notification, stored as tinyint unsigned. The numbers are
/// persisted: never renumber or reuse a value. 0 is deliberately unused.
/// </summary>
public enum NotificationSender : byte
{
    /// <summary>The eForm web host (BackendConfiguration plugin).</summary>
    PluginHost = 1,

    /// <summary>The background service container (service-backendconfiguration-plugin).</summary>
    ServiceContainer = 2
}
