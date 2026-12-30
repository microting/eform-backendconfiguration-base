// Copyright (c) 2007 - 2022 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Tests;

using System;
using System.Linq;
using System.Threading.Tasks;
using eForm.Infrastructure.Constants;
using Infrastructure.Data.Entities;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

[TestFixture]
public class AdhocTagUTest : DbTestFixture
{
    private static string GetRandomStr() => Guid.NewGuid().ToString();

    [Test]
    public async Task AdhocTag_Create_DoesSave_GlobalTag()
    {
        // Arrange
        var adhocTag = new AdhocTag
        {
            Name = GetRandomStr(),
            OwnerWorkerId = null,
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        // Act
        await adhocTag.Create(DbContext);

        var adhocTagList = DbContext.AdhocTags.AsNoTracking().ToList();
        var adhocTagVersionList = DbContext.AdhocTagVersions.AsNoTracking().ToList();

        // Assert
        Assert.That(adhocTagList.Count, Is.EqualTo(1));
        Assert.That(adhocTagVersionList.Count, Is.EqualTo(1));
        Assert.That(adhocTagList[0].Name, Is.EqualTo(adhocTag.Name));
        Assert.That(adhocTagList[0].OwnerWorkerId, Is.Null);
        Assert.That(adhocTagList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(adhocTagList[0].Version, Is.EqualTo(1));

        Assert.That(adhocTagVersionList[0].AdhocTagId, Is.EqualTo(adhocTag.Id));
        Assert.That(adhocTagVersionList[0].Name, Is.EqualTo(adhocTag.Name));
        Assert.That(adhocTagVersionList[0].OwnerWorkerId, Is.Null);
        Assert.That(adhocTagVersionList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(adhocTagVersionList[0].Version, Is.EqualTo(1));
    }

    [Test]
    public async Task AdhocTag_Create_DoesSave_UserOwnedTag()
    {
        // Arrange
        var adhocTag = new AdhocTag
        {
            Name = GetRandomStr(),
            OwnerWorkerId = 42,
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        // Act
        await adhocTag.Create(DbContext);

        var adhocTagList = DbContext.AdhocTags.AsNoTracking().ToList();
        var adhocTagVersionList = DbContext.AdhocTagVersions.AsNoTracking().ToList();

        // Assert
        Assert.That(adhocTagList[0].OwnerWorkerId, Is.EqualTo(42));
        Assert.That(adhocTagVersionList[0].OwnerWorkerId, Is.EqualTo(42));
    }

    [Test]
    public async Task AdhocTag_Update_DoesUpdate()
    {
        // Arrange
        var adhocTag = new AdhocTag
        {
            Name = GetRandomStr(),
            OwnerWorkerId = 42,
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        await adhocTag.Create(DbContext);
        var adhocTagOld = DbContext.AdhocTags.AsNoTracking().First();

        // Act
        adhocTag.Name = GetRandomStr();
        adhocTag.OwnerWorkerId = null;
        adhocTag.UpdatedByUserId = 2;

        await adhocTag.Update(DbContext);

        var adhocTagList = DbContext.AdhocTags.AsNoTracking().ToList();
        var adhocTagVersionList = DbContext.AdhocTagVersions.AsNoTracking().ToList();

        // Assert
        Assert.That(adhocTagList.Count, Is.EqualTo(1));
        Assert.That(adhocTagVersionList.Count, Is.EqualTo(2));
        Assert.That(adhocTagList[0].Name, Is.EqualTo(adhocTag.Name));
        Assert.That(adhocTagList[0].OwnerWorkerId, Is.Null);
        Assert.That(adhocTagList[0].UpdatedByUserId, Is.EqualTo(2));
        Assert.That(adhocTagList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(adhocTagList[0].Id, Is.EqualTo(adhocTag.Id));
        Assert.That(adhocTagList[0].Version, Is.EqualTo(2));

        Assert.That(adhocTagVersionList[0].AdhocTagId, Is.EqualTo(adhocTag.Id));
        Assert.That(adhocTagVersionList[0].Name, Is.EqualTo(adhocTagOld.Name));
        Assert.That(adhocTagVersionList[0].OwnerWorkerId, Is.EqualTo(42));
        Assert.That(adhocTagVersionList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(adhocTagVersionList[0].Version, Is.EqualTo(1));

        Assert.That(adhocTagVersionList[1].AdhocTagId, Is.EqualTo(adhocTag.Id));
        Assert.That(adhocTagVersionList[1].Name, Is.EqualTo(adhocTag.Name));
        Assert.That(adhocTagVersionList[1].OwnerWorkerId, Is.Null);
        Assert.That(adhocTagVersionList[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(adhocTagVersionList[1].Version, Is.EqualTo(2));
    }

    [Test]
    public async Task AdhocTag_Delete_DoesDelete()
    {
        // Arrange
        var adhocTag = new AdhocTag
        {
            Name = GetRandomStr(),
            OwnerWorkerId = 7,
            CreatedByUserId = 1,
            UpdatedByUserId = 1,
        };

        await adhocTag.Create(DbContext);

        // Act
        await adhocTag.Delete(DbContext);

        var adhocTagList = DbContext.AdhocTags.AsNoTracking().ToList();
        var adhocTagVersionList = DbContext.AdhocTagVersions.AsNoTracking().ToList();

        // Assert
        Assert.That(adhocTagList.Count, Is.EqualTo(1));
        Assert.That(adhocTagVersionList.Count, Is.EqualTo(2));
        Assert.That(adhocTagList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(adhocTagList[0].Id, Is.EqualTo(adhocTag.Id));
        Assert.That(adhocTagList[0].Version, Is.EqualTo(2));

        Assert.That(adhocTagVersionList[0].AdhocTagId, Is.EqualTo(adhocTag.Id));
        Assert.That(adhocTagVersionList[0].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Created));
        Assert.That(adhocTagVersionList[0].Version, Is.EqualTo(1));

        Assert.That(adhocTagVersionList[1].AdhocTagId, Is.EqualTo(adhocTag.Id));
        Assert.That(adhocTagVersionList[1].WorkflowState, Is.EqualTo(Constants.WorkflowStates.Removed));
        Assert.That(adhocTagVersionList[1].Version, Is.EqualTo(2));
    }
}
