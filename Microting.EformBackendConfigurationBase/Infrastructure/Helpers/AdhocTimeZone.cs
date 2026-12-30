// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Helpers;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Data;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// The tenant time zone for Adhoc deadlines (spec §8): the IANA id in the plugin setting
/// <see cref="SettingName"/>, with <see cref="Default"/> for a missing, empty or unknown value.
/// </summary>
public static class AdhocTimeZone
{
    public const string SettingName = "BackendConfigurationSettings:AdhocTimeZone";

    public const string Default = PropertyTimeZones.Default;

    /// <summary>The zone for <paramref name="configuredId"/>; never throws (see PropertyTimeZones.Resolve).</summary>
    public static TimeZoneInfo Resolve(string configuredId) => PropertyTimeZones.Resolve(configuredId);

    /// <summary>Reads <see cref="SettingName"/> from PluginConfigurationValues and resolves it.</summary>
    public static async Task<TimeZoneInfo> ResolveAsync(BackendConfigurationPnDbContext db, CancellationToken ct = default)
    {
        var configuredId = await db.PluginConfigurationValues
            .AsNoTracking()
            .Where(x => x.Name == SettingName)
            .Select(x => x.Value)
            .FirstOrDefaultAsync(ct)
            .ConfigureAwait(false);

        return Resolve(configuredId);
    }
}
