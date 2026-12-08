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
using eForm.Infrastructure.Constants;
using Infrastructure.Data.Entities;
using Infrastructure.Enum;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using NUnit.Framework;

// The raw SQL below concatenates only ids.
#pragma warning disable EF1002, EF1003

// CRUD, Version rows and UTC read-back for the AddAdhocM6Schema columns and tables (spec §4.6).
[TestFixture]
public class AdhocM6EntitiesUTest : DbTestFixture
{
    private async Task<AdhocTaskEntity> CreateAdhocTask(Action<AdhocTaskEntity> configure = null)
    {
        var property = new Property
        {
            Address = "Example Road 1",
            CHR = "12345",
            Name = "Example Farm",
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };
        await property.Create(DbContext);

        var task = new AdhocTaskEntity
        {
            Title = "Fix the gate",
            PropertyId = property.Id,
            CreatedByWorkerId = 1,
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };
        configure?.Invoke(task);
        await task.Create(DbContext);

        return task;
    }

    #region AdhocTaskEntity

    // Pins D1: the enums live outside Infrastructure.Data.Entities, so PnBase copies them to the Version row.
    [Test]
    public async Task AdhocTask_Create_WritesStatusAndNewColumns_ToTheVersionRow()
    {
        var task = await CreateAdhocTask(t =>
        {
            t.Status = AdhocTaskStatus.ToDistribute;
            t.Source = AdhocTaskSource.Web;
            t.SourceRef = "ref-1";
            t.CreatedByKind = AdhocActorKind.User;
            t.CreatedByEformUserId = 5;
            t.CreatedByName = "Jane Doe";
            t.DeadlineDate = new DateOnly(2026, 12, 24);
            t.DeadlineTimeMinutes = 600;
            t.EditVersion = 3;
            t.ClientRequestId = "req-1";
            t.CompletedByKind = AdhocActorKind.Worker;
            t.CompletedByUserId = 6;
            t.CompletedByName = "John Doe";
            t.PurgeAfter = new DateTime(2027, 1, 7, 0, 0, 0, DateTimeKind.Utc);
        });

        var row = DbContext.AdhocTasks.AsNoTracking().Single();
        var version = DbContext.AdhocTaskVersions.AsNoTracking().Single();

        Assert.Multiple(() =>
        {
            foreach (var (name, saved) in new (string, object)[] { ("task", row), ("version", version) })
            {
                dynamic r = saved;
                Assert.That((AdhocTaskStatus)r.Status, Is.EqualTo(AdhocTaskStatus.ToDistribute), name);
                Assert.That((AdhocTaskSource)r.Source, Is.EqualTo(AdhocTaskSource.Web), name);
                Assert.That((string)r.SourceRef, Is.EqualTo("ref-1"), name);
                Assert.That((AdhocActorKind)r.CreatedByKind, Is.EqualTo(AdhocActorKind.User), name);
                Assert.That((int?)r.CreatedByEformUserId, Is.EqualTo(5), name);
                Assert.That((string)r.CreatedByName, Is.EqualTo("Jane Doe"), name);
                Assert.That((DateOnly?)r.DeadlineDate, Is.EqualTo(new DateOnly(2026, 12, 24)), name);
                Assert.That((int?)r.DeadlineTimeMinutes, Is.EqualTo(600), name);
                Assert.That((int)r.EditVersion, Is.EqualTo(3), name);
                Assert.That((string)r.ClientRequestId, Is.EqualTo("req-1"), name);
                Assert.That((AdhocActorKind)r.CompletedByKind, Is.EqualTo(AdhocActorKind.Worker), name);
                Assert.That((int?)r.CompletedByUserId, Is.EqualTo(6), name);
                Assert.That((string)r.CompletedByName, Is.EqualTo("John Doe"), name);
                Assert.That((DateTime?)r.PurgeAfter, Is.EqualTo(new DateTime(2027, 1, 7)), name);
            }

            Assert.That(version.AdhocTaskEntityId, Is.EqualTo(task.Id));
            Assert.That(version.FolderId, Is.Null);
        });
    }

    [Test]
    public async Task AdhocTask_NewWithoutStatus_DefaultsToNew()
    {
        Assert.That(new AdhocTaskEntity().Status, Is.EqualTo(AdhocTaskStatus.New));

        var task = await CreateAdhocTask();

        Assert.That(DbContext.AdhocTasks.AsNoTracking().Single(x => x.Id == task.Id).Status, Is.EqualTo(AdhocTaskStatus.New));
        Assert.That(DbContext.Database.SqlQueryRaw<int>("SELECT `Status` AS `Value` FROM `AdhocTasks`").ToList(),
            Is.EqualTo(new[] { 2 }));
    }

    [Test]
    public async Task AdhocTask_Update_BumpsVersion_WritesSecondVersionRow()
    {
        var task = await CreateAdhocTask();

        task.Status = AdhocTaskStatus.InProgress;
        await task.Update(DbContext);

        var versions = DbContext.AdhocTaskVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(DbContext.AdhocTasks.AsNoTracking().Single().Version, Is.EqualTo(2));
            Assert.That(versions.Select(x => x.Status), Is.EqualTo(new[] { AdhocTaskStatus.New, AdhocTaskStatus.InProgress }));
            Assert.That(versions.Select(x => x.Version), Is.EqualTo(new[] { 1, 2 }));
        });
    }

    [Test]
    public async Task AdhocTask_FolderId_ReferencesAFolder()
    {
        var folder = new AdhocFolder { Name = "Stalde", CreatedByUserId = 1, UpdatedByUserId = 1 };
        await folder.Create(DbContext);

        var task = await CreateAdhocTask(t => t.FolderId = folder.Id);

        var loaded = DbContext.AdhocTasks.AsNoTracking().Include(x => x.Folder).Single(x => x.Id == task.Id);
        Assert.That(loaded.Folder.Name, Is.EqualTo("Stalde"));
        Assert.That(DbContext.AdhocTaskVersions.AsNoTracking().Single().FolderId, Is.EqualTo(folder.Id));
    }

    #endregion

    #region AdhocTaskComment / AdhocTaskPhoto

    [Test]
    public async Task AdhocTaskComment_Create_WritesNewColumns_ToTheVersionRow()
    {
        var task = await CreateAdhocTask();
        var comment = new AdhocTaskComment
        {
            AdhocTaskId = task.Id,
            AuthorWorkerId = 0,
            AuthorKind = AdhocActorKind.User,
            AuthorUserId = 9,
            AuthorName = "Jane Doe",
            ClientRequestId = "req-2",
            Text = "On it",
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        await comment.Create(DbContext);

        var version = DbContext.AdhocTaskCommentVersions.AsNoTracking().Single();
        Assert.Multiple(() =>
        {
            Assert.That(version.AdhocTaskCommentId, Is.EqualTo(comment.Id));
            Assert.That(version.AuthorKind, Is.EqualTo(AdhocActorKind.User));
            Assert.That(version.AuthorUserId, Is.EqualTo(9));
            Assert.That(version.AuthorName, Is.EqualTo("Jane Doe"));
            Assert.That(version.ClientRequestId, Is.EqualTo("req-2"));
        });
    }

    [Test]
    public async Task AdhocTaskPhoto_Create_WritesUploader_ToTheVersionRow()
    {
        var task = await CreateAdhocTask();
        var photo = new AdhocTaskPhoto
        {
            AdhocTaskId = task.Id,
            UploadedDataId = 42,
            ContentType = "image/jpeg",
            UploadedByWorkerId = 3,
            UploadedByUserId = 4,
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        await photo.Create(DbContext);

        var version = DbContext.AdhocTaskPhotoVersions.AsNoTracking().Single();
        Assert.That(version.UploadedByWorkerId, Is.EqualTo(3));
        Assert.That(version.UploadedByUserId, Is.EqualTo(4));
    }

    #endregion

    #region AdhocFolder

    [Test]
    public async Task AdhocFolder_Create_DoesSave()
    {
        var parent = new AdhocFolder { Name = "Stalde", SortOrder = 1, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await parent.Create(DbContext);
        var child = new AdhocFolder { Name = "Stald 1", ParentId = parent.Id, SortOrder = 2, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await child.Create(DbContext);

        var list = DbContext.AdhocFolders.AsNoTracking().Include(x => x.Children).OrderBy(x => x.Id).ToList();
        var versions = DbContext.AdhocFolderVersions.AsNoTracking().OrderBy(x => x.Id).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(list.Count, Is.EqualTo(2));
            Assert.That(list[0].Children.Select(x => x.Name), Is.EqualTo(new[] { "Stald 1" }));
            Assert.That(list[1].ParentId, Is.EqualTo(parent.Id));
            Assert.That(list[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
            Assert.That(versions.Count, Is.EqualTo(2));
            Assert.That(versions[1].AdhocFolderId, Is.EqualTo(child.Id));
            Assert.That(versions[1].ParentId, Is.EqualTo(parent.Id));
            Assert.That(versions[1].Name, Is.EqualTo("Stald 1"));
            Assert.That(versions[1].SortOrder, Is.EqualTo(2));
        });
    }

    [Test]
    public async Task AdhocFolder_Update_DoesUpdate()
    {
        var folder = new AdhocFolder { Name = "Stalde", CreatedByUserId = 1, UpdatedByUserId = 1 };
        await folder.Create(DbContext);

        folder.Name = "Marker";
        folder.SortOrder = 5;
        await folder.Update(DbContext);

        var versions = DbContext.AdhocFolderVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(DbContext.AdhocFolders.AsNoTracking().Single().Version, Is.EqualTo(2));
            Assert.That(versions.Select(x => x.Name), Is.EqualTo(new[] { "Stalde", "Marker" }));
            Assert.That(versions[1].SortOrder, Is.EqualTo(5));
        });
    }

    [Test]
    public async Task AdhocFolder_Delete_SoftDeletes()
    {
        var folder = new AdhocFolder { Name = "Stalde", CreatedByUserId = 1, UpdatedByUserId = 1 };
        await folder.Create(DbContext);

        await folder.Delete(DbContext);

        var versions = DbContext.AdhocFolderVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.Multiple(() =>
        {
            Assert.That(DbContext.AdhocFolders.AsNoTracking().Single().WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
            Assert.That(versions.Count, Is.EqualTo(2));
            Assert.That(versions[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        });
    }

    [Test]
    public async Task AdhocFolder_DeleteParentRow_WithChild_IsRestricted()
    {
        var parent = new AdhocFolder { Name = "Stalde", CreatedByUserId = 1, UpdatedByUserId = 1 };
        await parent.Create(DbContext);
        var child = new AdhocFolder { Name = "Stald 1", ParentId = parent.Id, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await child.Create(DbContext);

        Assert.That(() => DbContext.Database.ExecuteSqlRaw("DELETE FROM `AdhocFolders` WHERE `Id` = " + parent.Id),
            Throws.InstanceOf<MySqlException>().With.Message.Contains("foreign key constraint fails"));
    }

    #endregion

    #region AdhocTaskGroupAssignment

    [Test]
    public async Task AdhocTaskGroupAssignment_Create_DoesSave()
    {
        var task = await CreateAdhocTask();
        var assignment = new AdhocTaskGroupAssignment
            { AdhocTaskId = task.Id, WorkerTagId = 11, CreatedByUserId = 1, UpdatedByUserId = 1 };

        await assignment.Create(DbContext);

        var row = DbContext.AdhocTaskGroupAssignments.AsNoTracking().Single();
        var version = DbContext.AdhocTaskGroupAssignmentVersions.AsNoTracking().Single();
        Assert.Multiple(() =>
        {
            Assert.That(row.AdhocTaskId, Is.EqualTo(task.Id));
            Assert.That(row.WorkerTagId, Is.EqualTo(11));
            Assert.That(version.AdhocTaskGroupAssignmentId, Is.EqualTo(assignment.Id));
            Assert.That(version.AdhocTaskId, Is.EqualTo(task.Id));
            Assert.That(version.WorkerTagId, Is.EqualTo(11));
        });
    }

    [Test]
    public async Task AdhocTaskGroupAssignment_Update_DoesUpdate()
    {
        var task = await CreateAdhocTask();
        var assignment = new AdhocTaskGroupAssignment
            { AdhocTaskId = task.Id, WorkerTagId = 11, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await assignment.Create(DbContext);

        assignment.WorkerTagId = 12;
        await assignment.Update(DbContext);

        var versions = DbContext.AdhocTaskGroupAssignmentVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.That(DbContext.AdhocTaskGroupAssignments.AsNoTracking().Single().Version, Is.EqualTo(2));
        Assert.That(versions.Select(x => x.WorkerTagId), Is.EqualTo(new[] { 11, 12 }));
    }

    [Test]
    public async Task AdhocTaskGroupAssignment_Delete_SoftDeletes()
    {
        var task = await CreateAdhocTask();
        var assignment = new AdhocTaskGroupAssignment
            { AdhocTaskId = task.Id, WorkerTagId = 11, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await assignment.Create(DbContext);

        await assignment.Delete(DbContext);

        var versions = DbContext.AdhocTaskGroupAssignmentVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.That(DbContext.AdhocTaskGroupAssignments.AsNoTracking().Single().WorkflowState,
            Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(versions.Count, Is.EqualTo(2));
        Assert.That(versions[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
    }

    #endregion

    #region AdhocRule / AdhocRuleGroup

    [Test]
    public async Task AdhocRule_Create_DoesSave()
    {
        var rule = new AdhocRule { Key = "submit_only", Enabled = false, AppliesToAll = true, CreatedByUserId = 1, UpdatedByUserId = 1 };

        await rule.Create(DbContext);

        var row = DbContext.AdhocRules.AsNoTracking().Single();
        var version = DbContext.AdhocRuleVersions.AsNoTracking().Single();
        Assert.Multiple(() =>
        {
            Assert.That(row.Key, Is.EqualTo("submit_only"));
            Assert.That(row.Enabled, Is.False);
            Assert.That(row.AppliesToAll, Is.True);
            Assert.That(version.AdhocRuleId, Is.EqualTo(rule.Id));
            Assert.That(version.Key, Is.EqualTo("submit_only"));
            Assert.That(version.AppliesToAll, Is.True);
        });
    }

    [Test]
    public async Task AdhocRule_Update_DoesUpdate()
    {
        var rule = new AdhocRule { Key = "submit_only", AppliesToAll = true, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await rule.Create(DbContext);

        rule.Enabled = true;
        await rule.Update(DbContext);

        var versions = DbContext.AdhocRuleVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.That(DbContext.AdhocRules.AsNoTracking().Single().Version, Is.EqualTo(2));
        Assert.That(versions.Select(x => x.Enabled), Is.EqualTo(new[] { false, true }));
    }

    [Test]
    public async Task AdhocRule_Delete_SoftDeletes()
    {
        var rule = new AdhocRule { Key = "submit_only", CreatedByUserId = 1, UpdatedByUserId = 1 };
        await rule.Create(DbContext);

        await rule.Delete(DbContext);

        var versions = DbContext.AdhocRuleVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.That(DbContext.AdhocRules.AsNoTracking().Single().WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(versions.Count, Is.EqualTo(2));
        Assert.That(versions[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
    }

    private async Task<AdhocRule> CreateRule()
    {
        var rule = new AdhocRule { Key = "submit_only", CreatedByUserId = 1, UpdatedByUserId = 1 };
        await rule.Create(DbContext);
        return rule;
    }

    [Test]
    public async Task AdhocRuleGroup_Create_DoesSave()
    {
        var rule = await CreateRule();
        var group = new AdhocRuleGroup { AdhocRuleId = rule.Id, WorkerTagId = 21, CreatedByUserId = 1, UpdatedByUserId = 1 };

        await group.Create(DbContext);

        var row = DbContext.AdhocRuleGroups.AsNoTracking().Include(x => x.AdhocRule).Single();
        var version = DbContext.AdhocRuleGroupVersions.AsNoTracking().Single();
        Assert.Multiple(() =>
        {
            Assert.That(row.AdhocRule.Key, Is.EqualTo("submit_only"));
            Assert.That(row.WorkerTagId, Is.EqualTo(21));
            Assert.That(version.AdhocRuleGroupId, Is.EqualTo(group.Id));
            Assert.That(version.AdhocRuleId, Is.EqualTo(rule.Id));
            Assert.That(version.WorkerTagId, Is.EqualTo(21));
        });
    }

    [Test]
    public async Task AdhocRuleGroup_Update_DoesUpdate()
    {
        var rule = await CreateRule();
        var group = new AdhocRuleGroup { AdhocRuleId = rule.Id, WorkerTagId = 21, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await group.Create(DbContext);

        group.WorkerTagId = 22;
        await group.Update(DbContext);

        var versions = DbContext.AdhocRuleGroupVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.That(DbContext.AdhocRuleGroups.AsNoTracking().Single().Version, Is.EqualTo(2));
        Assert.That(versions.Select(x => x.WorkerTagId), Is.EqualTo(new[] { 21, 22 }));
    }

    [Test]
    public async Task AdhocRuleGroup_Delete_SoftDeletes()
    {
        var rule = await CreateRule();
        var group = new AdhocRuleGroup { AdhocRuleId = rule.Id, WorkerTagId = 21, CreatedByUserId = 1, UpdatedByUserId = 1 };
        await group.Create(DbContext);

        await group.Delete(DbContext);

        var versions = DbContext.AdhocRuleGroupVersions.AsNoTracking().OrderBy(x => x.Id).ToList();
        Assert.That(DbContext.AdhocRuleGroups.AsNoTracking().Single().WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(versions.Count, Is.EqualTo(2));
        Assert.That(versions[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
    }

    #endregion

    #region Append-only tables (no Version table)

    [Test]
    public async Task AdhocTaskEvent_Create_DoesSave_WithoutAVersionTable()
    {
        var task = await CreateAdhocTask();
        var occurredAt = new DateTime(2026, 12, 8, 10, 15, 30, DateTimeKind.Utc);
        var adhocEvent = new AdhocTaskEvent
        {
            AdhocTaskId = task.Id,
            Type = AdhocEventType.Edited,
            ActorKind = AdhocActorKind.Worker,
            ActorSiteId = 7,
            ActorName = "Jane Doe",
            OccurredAt = occurredAt,
            Channel = AdhocChannel.App,
            PayloadJson = "{\"fields\":[\"title\"]}",
            ClientRequestId = "req-3",
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        await adhocEvent.Create(DbContext);

        var row = DbContext.AdhocTaskEvents.AsNoTracking().Single();
        Assert.Multiple(() =>
        {
            Assert.That(row.AdhocTaskId, Is.EqualTo(task.Id));
            Assert.That(row.Type, Is.EqualTo(AdhocEventType.Edited));
            Assert.That(row.ActorKind, Is.EqualTo(AdhocActorKind.Worker));
            Assert.That(row.ActorSiteId, Is.EqualTo(7));
            Assert.That(row.ActorName, Is.EqualTo("Jane Doe"));
            Assert.That(row.Channel, Is.EqualTo(AdhocChannel.App));
            Assert.That(row.PayloadJson, Is.EqualTo("{\"fields\":[\"title\"]}"));
            Assert.That(row.ClientRequestId, Is.EqualTo("req-3"));
            Assert.That(row.Latitude, Is.Null);
            Assert.That(DbContext.Model.FindEntityType(typeof(AdhocTaskEvent).FullName + "Version"), Is.Null);
        });
    }

    [Test]
    public async Task AdhocTaskSeen_Create_DoesSave_WithoutAVersionTable()
    {
        var task = await CreateAdhocTask();
        var seen = new AdhocTaskSeen
        {
            AdhocTaskId = task.Id,
            SiteId = 7,
            FirstSeenAt = new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc),
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        await seen.Create(DbContext);

        var row = DbContext.AdhocTaskSeen.AsNoTracking().Single();
        Assert.That(row.AdhocTaskId, Is.EqualTo(task.Id));
        Assert.That(row.SiteId, Is.EqualTo(7));
        Assert.That(DbContext.Model.FindEntityType(typeof(AdhocTaskSeen).FullName + "Version"), Is.Null);
    }

    [Test]
    public async Task AdhocNotification_Create_DoesSave_WithoutAVersionTable()
    {
        var notification = new AdhocNotification
        {
            Type = AdhocNotificationType.Assigned,
            AdhocTaskId = 123,
            RecipientSiteId = 7,
            Channel = AdhocNotificationChannel.Push,
            PayloadJson = "{}",
            Status = AdhocNotificationStatus.Pending,
            NextAttemptAt = new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc),
            DedupeKey = "assigned:123:7",
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        await notification.Create(DbContext);

        var row = DbContext.AdhocNotifications.AsNoTracking().Single();
        Assert.Multiple(() =>
        {
            Assert.That(row.Type, Is.EqualTo(AdhocNotificationType.Assigned));
            Assert.That(row.AdhocTaskId, Is.EqualTo(123), "no FK: the task need not exist");
            Assert.That(row.RecipientSiteId, Is.EqualTo(7));
            Assert.That(row.Channel, Is.EqualTo(AdhocNotificationChannel.Push));
            Assert.That(row.Status, Is.EqualTo(AdhocNotificationStatus.Pending));
            Assert.That(row.Attempts, Is.EqualTo(0));
            Assert.That(row.SentAt, Is.Null);
            Assert.That(row.DedupeKey, Is.EqualTo("assigned:123:7"));
            Assert.That(DbContext.Model.FindEntityType(typeof(AdhocNotification).FullName + "Version"), Is.Null);
        });
    }

    [Test]
    public async Task UtcColumns_ReadBackAsUtc()
    {
        var task = await CreateAdhocTask();
        var instant = new DateTime(2026, 12, 8, 23, 30, 0, DateTimeKind.Utc);
        await new AdhocTaskEvent
        {
            AdhocTaskId = task.Id, Type = AdhocEventType.Seen, OccurredAt = instant, CreatedByUserId = 1, UpdatedByUserId = 1
        }.Create(DbContext);
        await new AdhocTaskSeen
        {
            AdhocTaskId = task.Id, SiteId = 7, FirstSeenAt = instant, CreatedByUserId = 1, UpdatedByUserId = 1
        }.Create(DbContext);
        await new AdhocNotification
        {
            AdhocTaskId = task.Id, NextAttemptAt = instant, SentAt = instant, DedupeKey = "k", CreatedByUserId = 1,
            UpdatedByUserId = 1
        }.Create(DbContext);

        var occurredAt = DbContext.AdhocTaskEvents.AsNoTracking().Single().OccurredAt;
        var firstSeenAt = DbContext.AdhocTaskSeen.AsNoTracking().Single().FirstSeenAt;
        var notification = DbContext.AdhocNotifications.AsNoTracking().Single();

        Assert.Multiple(() =>
        {
            Assert.That(occurredAt, Is.EqualTo(instant));
            Assert.That(occurredAt.Kind, Is.EqualTo(DateTimeKind.Utc), "AdhocTaskEvent.OccurredAt");
            Assert.That(firstSeenAt.Kind, Is.EqualTo(DateTimeKind.Utc), "AdhocTaskSeen.FirstSeenAt");
            Assert.That(notification.NextAttemptAt.Kind, Is.EqualTo(DateTimeKind.Utc), "AdhocNotification.NextAttemptAt");
            Assert.That(notification.SentAt!.Value.Kind, Is.EqualTo(DateTimeKind.Utc), "AdhocNotification.SentAt");
        });
    }

    #endregion
}
