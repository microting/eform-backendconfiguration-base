// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using Infrastructure.Const;
using NUnit.Framework;

// The shared-areas values (SharedAreasHalebid) are persisted ints: they never shift.
[TestFixture]
public class SharedAreasEnumsUTest
{
    [Test]
    public void Enums_Values()
    {
        Assert.Multiple(() =>
        {
            Assert.That((int)PropertyLocationKind.PropertyRoot, Is.EqualTo(4));
            Assert.That((int)LocationModule.Compliance, Is.EqualTo(1));
            Assert.That((int)LocationModule.TailBite, Is.EqualTo(2));
            Assert.That((int)LocationModule.Chemicals, Is.EqualTo(3));
            Assert.That((int)LocationModule.Board, Is.EqualTo(4));
            Assert.That((int)LocationModule.Adhoc, Is.EqualTo(5));
            Assert.That((int)LocationModule.TankTasks, Is.EqualTo(6));
        });
    }
}
