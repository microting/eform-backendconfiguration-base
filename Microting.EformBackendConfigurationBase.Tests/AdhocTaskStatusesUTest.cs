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
using Infrastructure.Enum;
using Infrastructure.Helpers;
using NUnit.Framework;

// Status <-> the legacy Completed/Archived booleans (spec §4.2 backfill, §5.3 sync).
[TestFixture]
public class AdhocTaskStatusesUTest
{
    [TestCase(false, false, AdhocTaskStatus.New)]
    [TestCase(true, false, AdhocTaskStatus.Done)]
    [TestCase(false, true, AdhocTaskStatus.Archived)]
    [TestCase(true, true, AdhocTaskStatus.Archived)]
    public void FromLegacyFlags_FollowsTheBackfillRule(bool completed, bool archived, AdhocTaskStatus expected)
        => Assert.That(AdhocTaskStatuses.FromLegacyFlags(completed, archived), Is.EqualTo(expected));

    [TestCase(AdhocTaskStatus.Done, false, true)]
    [TestCase(AdhocTaskStatus.Done, true, true)]
    [TestCase(AdhocTaskStatus.Archived, true, true)]
    [TestCase(AdhocTaskStatus.Archived, false, false)]
    [TestCase(AdhocTaskStatus.New, true, false)]
    [TestCase(AdhocTaskStatus.InProgress, true, false)]
    [TestCase(AdhocTaskStatus.ToDistribute, false, false)]
    [TestCase(AdhocTaskStatus.Unspecified, false, false)]
    public void CompletedFlag_IsDoneOrArchivedAfterCompletion(AdhocTaskStatus status, bool hasCompletedAt, bool expected)
    {
        DateTime? completedAt = hasCompletedAt ? new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc) : null;

        Assert.That(AdhocTaskStatuses.CompletedFlag(status, completedAt), Is.EqualTo(expected));
    }

    [TestCase(AdhocTaskStatus.Archived, true)]
    [TestCase(AdhocTaskStatus.Done, false)]
    [TestCase(AdhocTaskStatus.New, false)]
    [TestCase(AdhocTaskStatus.InProgress, false)]
    [TestCase(AdhocTaskStatus.ToDistribute, false)]
    [TestCase(AdhocTaskStatus.Unspecified, false)]
    public void ArchivedFlag_IsOnlyArchived(AdhocTaskStatus status, bool expected)
        => Assert.That(AdhocTaskStatuses.ArchivedFlag(status), Is.EqualTo(expected));

    // The persisted numbers (spec §4.1); never renumber.
    [Test]
    public void Enums_KeepTheirPersistedNumbers()
    {
        Assert.Multiple(() =>
        {
            Assert.That((int)AdhocTaskStatus.Unspecified, Is.EqualTo(0));
            Assert.That((int)AdhocTaskStatus.ToDistribute, Is.EqualTo(1));
            Assert.That((int)AdhocTaskStatus.New, Is.EqualTo(2));
            Assert.That((int)AdhocTaskStatus.InProgress, Is.EqualTo(3));
            Assert.That((int)AdhocTaskStatus.Done, Is.EqualTo(4));
            Assert.That((int)AdhocTaskStatus.Archived, Is.EqualTo(5));
            Assert.That((int)AdhocActorKind.System, Is.EqualTo(2));
            Assert.That((int)AdhocTaskSource.Control, Is.EqualTo(4));
            Assert.That((int)AdhocChannel.System, Is.EqualTo(2));
            Assert.That((int)AdhocEventType.Created, Is.EqualTo(1));
            Assert.That((int)AdhocEventType.RuleApplied, Is.EqualTo(17));
            Assert.That((int)AdhocNotificationType.Overdue, Is.EqualTo(6));
            Assert.That((int)AdhocNotificationStatus.Skipped, Is.EqualTo(3));
            Assert.That((int)AdhocNotificationChannel.Email, Is.EqualTo(1));
            Assert.That((int)AdhocDeadlineState.Done, Is.EqualTo(5));
        });
    }
}
