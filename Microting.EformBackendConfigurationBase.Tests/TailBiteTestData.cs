// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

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
