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
