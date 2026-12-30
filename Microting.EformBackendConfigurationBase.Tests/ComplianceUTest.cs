// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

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
