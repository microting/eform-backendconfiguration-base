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
using Infrastructure.Data.Factories;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

// The control_reminder kind is accepted by the outbox planner. Own database, migrated once.
[TestFixture]
public class TaskNotificationControlReminderUTest
{
    private const string DatabaseName = "backend-configuration-pn-task-notification-control-reminder-tests";

    private const string ConnectionString =
        "Server = localhost; port = 3306; Database = " + DatabaseName +
        "; user = root; password = secretpassword; Convert Zero Datetime = true;";

    private static readonly DateTime Now = new(2026, 11, 23, 8, 0, 0, DateTimeKind.Utc);

    private BackendConfigurationPnDbContext _dbContext;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        using var dbContext = CreateContext();
        dbContext.Database.EnsureDeleted();
        dbContext.Database.Migrate();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        using var dbContext = CreateContext();
        dbContext.Database.EnsureDeleted();
    }

    [SetUp]
    public void Setup()
    {
        _dbContext = CreateContext();
        _dbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE `TaskNotifications`");
    }

    [TearDown]
    public void TearDown() => _dbContext.Dispose();

    [Test]
    public async Task Plan_ControlReminderKind_Accepted_KeyedLikeTaskDue()
    {
        Assert.That(TaskNotificationKinds.ControlReminder, Is.EqualTo("control_reminder"));

        var first = await TaskNotificationOutbox.PlanAsync(_dbContext, [Plan(TaskNotificationKinds.ControlReminder)], Now);
        var again = await TaskNotificationOutbox.PlanAsync(_dbContext, [Plan(TaskNotificationKinds.ControlReminder)], Now.AddMinutes(1));

        Assert.Multiple(() =>
        {
            Assert.That(first.Inserted, Is.EqualTo(1));
            Assert.That(again.Inserted, Is.EqualTo(0));
            Assert.That(again.Revived, Is.EqualTo(0));
        });
        var rows = await _dbContext.TaskNotifications.ToListAsync();
        Assert.That(rows, Has.Count.EqualTo(1));
        Assert.That(rows[0].Kind, Is.EqualTo(TaskNotificationKinds.ControlReminder));
        Assert.That(rows[0].State, Is.EqualTo(TaskNotificationState.Pending));

        // The kind is part of the key: the same task as task_due is a separate reminder.
        var other = await TaskNotificationOutbox.PlanAsync(_dbContext, [Plan(TaskNotificationKinds.TaskDue)], Now);
        Assert.That(other.Inserted, Is.EqualTo(1));
    }

    [TestCase("control_reminders")]
    [TestCase("task_late")]
    public void Plan_UnknownKind_StillRefused(string kind)
    {
        Assert.That(async () => await TaskNotificationOutbox.PlanAsync(_dbContext, [Plan(kind)], Now),
            Throws.InstanceOf<ArgumentException>());
    }

    private static TaskNotificationPlan Plan(string kind)
        => new(1, 5, 10, "2026-11-23", null, kind, Now.AddMinutes(60), Now.AddMinutes(50), "Title", "Body");

    private static BackendConfigurationPnDbContext CreateContext()
    {
        var dbContext = new BackendConfigurationPnContextFactory().CreateDbContext(new[] { ConnectionString });
        dbContext.Database.SetCommandTimeout(600);
        return dbContext;
    }
}
