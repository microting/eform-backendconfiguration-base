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
using System.Linq;
using System.Threading.Tasks;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public class ComplianceUTest : DbTestFixture
{
    protected override void DoSetup()
    {
        // The shared DbTestFixture.ClearDb does not touch the Compliance tables. One open connection keeps
        // the FOREIGN_KEY_CHECKS session setting across the statements.
        DbContext.Database.OpenConnection();
        try
        {
            try
            {
                DbContext.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 0");
                DbContext.Database.ExecuteSqlRaw("TRUNCATE `ComplianceVersions`");
                DbContext.Database.ExecuteSqlRaw("TRUNCATE `Compliances`");
            }
            finally
            {
                DbContext.Database.ExecuteSqlRaw("SET FOREIGN_KEY_CHECKS = 1");
            }
        }
        finally
        {
            DbContext.Database.CloseConnection();
        }
    }

    private static Compliance NewCompliance() => new()
    {
        CreatedByUserId = 1,
        UpdatedByUserId = 1,
        ItemName = "Task",
        Deadline = new DateTime(2026, 3, 10),
        StartDate = new DateTime(2026, 3, 1),
    };

    [Test]
    public async Task Compliance_Create_LeavesOriginalDateNull()
    {
        var compliance = NewCompliance();
        await compliance.Create(DbContext);

        Assert.Multiple(() =>
        {
            Assert.That(DbContext.Compliances.AsNoTracking().Single().OriginalDate, Is.Null);
            Assert.That(DbContext.ComplianceVersions.AsNoTracking().Single().OriginalDate, Is.Null);
        });
    }

    [Test]
    public async Task Compliance_Update_CopiesOriginalDateToVersion()
    {
        var compliance = NewCompliance();
        await compliance.Create(DbContext);

        compliance.OriginalDate = new DateTime(2026, 3, 8);
        await compliance.Update(DbContext);

        var saved = DbContext.Compliances.AsNoTracking().Single();
        var versions = DbContext.ComplianceVersions.AsNoTracking().OrderBy(v => v.Version).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(saved.OriginalDate, Is.EqualTo(new DateTime(2026, 3, 8)));
            Assert.That(saved.Deadline, Is.EqualTo(new DateTime(2026, 3, 10)), "Deadline is the shown day and is untouched");
            Assert.That(versions, Has.Count.EqualTo(2));
            Assert.That(versions[0].OriginalDate, Is.Null);
            Assert.That(versions[1].OriginalDate, Is.EqualTo(new DateTime(2026, 3, 8)));
        });
    }
}
