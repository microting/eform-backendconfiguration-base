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

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Threading.Tasks;
using Infrastructure.Const;
using Infrastructure.Data;
using Infrastructure.Data.Entities;

// Shared rows for Halebid's base tests.
internal static class TailBiteTestData
{
    // The FKs on PropertyLocationId need a real shared place.
    public static async Task<PropertyLocation> NewPropertyLocation(BackendConfigurationPnDbContext dbContext,
        string qrCode = null)
    {
        var place = new PropertyLocation
        {
            PropertyId = 1, Kind = PropertyLocationKind.Stable, Name = "Stald 1", QrCode = qrCode,
            CreatedByUserId = 1, UpdatedByUserId = 1
        };
        await place.Create(dbContext);
        return place;
    }

    public static TailBiteOutbreak Open(int propertyLocationId) => new()
    {
        PropertyId = 1, PropertyLocationId = propertyLocationId, RuleId = 1, RuleVersion = 1,
        OpenedAt = new DateTime(2026, 10, 1, 6, 0, 0, DateTimeKind.Utc), OpenedByRegistrationId = 1
    };

    // Without at: registered 06:12, received five seconds later. With at: registered, received and effective at it.
    public static TailBiteRegistration NewRegistration(Guid uuid, DateTime? at = null) => new()
    {
        PropertyId = 1, SiteId = 7, ClientUuid = uuid,
        RegisteredAt = at ?? new DateTime(2026, 10, 1, 6, 12, 0, DateTimeKind.Utc),
        ReceivedAt = at ?? new DateTime(2026, 10, 1, 6, 12, 5, DateTimeKind.Utc),
        EffectiveAt = at ?? new DateTime(2026, 10, 1, 6, 12, 0, DateTimeKind.Utc)
    };
}
