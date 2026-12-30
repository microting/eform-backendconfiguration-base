// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using System.Threading.Tasks;
using eFormApi.BasePn.Infrastructure.Database.Entities;
using Infrastructure.Helpers;
using NUnit.Framework;

// The tenant zone for Adhoc deadlines (spec §8): the pure fallback rules, and the plugin setting.
[TestFixture]
public class AdhocTimeZoneUTest : DbTestFixture
{
    [TestCase(null)]
    [TestCase("")]
    [TestCase("Not/AZone")]
    public void Resolve_NullEmptyOrUnknown_IsCopenhagen(string id)
        => Assert.That(AdhocTimeZone.Resolve(id).Id, Is.EqualTo("Europe/Copenhagen"));

    [Test]
    public void Default_IsCopenhagen()
        => Assert.That(AdhocTimeZone.Default, Is.EqualTo("Europe/Copenhagen"));

    [Test]
    public void Resolve_KnownZone_IsThatZone()
        => Assert.That(AdhocTimeZone.Resolve("Europe/London").Id, Is.EqualTo("Europe/London"));

    [Test]
    public void SettingName_IsTheSpecKey()
        => Assert.That(AdhocTimeZone.SettingName, Is.EqualTo("BackendConfigurationSettings:AdhocTimeZone"));

    [Test]
    public async Task ResolveAsync_NoSetting_IsCopenhagen()
        => Assert.That((await AdhocTimeZone.ResolveAsync(DbContext)).Id, Is.EqualTo("Europe/Copenhagen"));

    [Test]
    public async Task ResolveAsync_Setting_IsThatZone()
    {
        await AddSetting("Europe/London");

        Assert.That((await AdhocTimeZone.ResolveAsync(DbContext)).Id, Is.EqualTo("Europe/London"));
    }

    [Test]
    public async Task ResolveAsync_UnknownSetting_FallsBackToCopenhagen()
    {
        await AddSetting("Not/AZone");

        Assert.That((await AdhocTimeZone.ResolveAsync(DbContext)).Id, Is.EqualTo("Europe/Copenhagen"));
    }

    private async Task AddSetting(string value)
    {
        DbContext.PluginConfigurationValues.Add(new PluginConfigurationValue
        {
            Name = AdhocTimeZone.SettingName,
            Value = value,
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        });
        await DbContext.SaveChangesAsync();
    }
}
