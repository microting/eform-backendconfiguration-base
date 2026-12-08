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
