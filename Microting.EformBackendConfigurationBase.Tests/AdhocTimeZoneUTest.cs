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
