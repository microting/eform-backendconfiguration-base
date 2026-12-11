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
using Infrastructure.Data.Entities;
using Infrastructure.Enum;
using Infrastructure.Helpers;
using NUnit.Framework;

// NotificationDispatchBuilder: pure, no database.
[TestFixture]
public class NotificationDispatchBuilderUTest
{
    // Fresh per call so no token-shaped literal lives in the source.
    private static string Fcm() => Guid.NewGuid().ToString("N");

    private static readonly DateTime Now = new(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc);

    // Token-shaped (a 68-character run of token characters), generated per run.
    private static readonly string TokenLike =
        "fcm:" + Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");

    private static NotificationDispatchSubject Subject(NotificationDispatchKind kind = NotificationDispatchKind.TaskReminder) =>
        new(kind, NotificationSender.ServiceContainer, "eform", 42,
            TaskNotificationId: 7, PropertyId: 3, AreaRulePlanningId: 11, PlanDayKey: "2026-12-10",
            PlannedStartUtc: Now.AddMinutes(30));

    private static DeviceToken Token(int id) => new()
    {
        Id = id,
        AppId = "eform",
        InstallationId = "install-" + id,
        FcmToken = Fcm() + id,
        SdkSiteId = 42,
        Platform = "android",
        AppVersion = "3.1.0",
        DeviceModel = "Pixel 8",
        OsVersion = "15"
    };

    [Test]
    public void Build_CopiesTheSubjectAndCounters()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 3);
        builder.Accepted(Token(1));
        builder.Accepted(Token(2));
        builder.Failed(Token(3), "unregistered");

        var row = builder.Build(Now);

        Assert.Multiple(() =>
        {
            Assert.That(row.DispatchedAtUtc, Is.EqualTo(Now));
            Assert.That(row.DispatchedAtUtc.Kind, Is.EqualTo(DateTimeKind.Utc));
            Assert.That(row.Kind, Is.EqualTo(NotificationDispatchKind.TaskReminder));
            Assert.That(row.Sender, Is.EqualTo(NotificationSender.ServiceContainer));
            Assert.That(row.AppId, Is.EqualTo("eform"));
            Assert.That(row.SdkSiteId, Is.EqualTo(42));
            Assert.That(row.TaskNotificationId, Is.EqualTo(7));
            Assert.That(row.PropertyId, Is.EqualTo(3));
            Assert.That(row.AreaRulePlanningId, Is.EqualTo(11));
            Assert.That(row.PlanDayKey, Is.EqualTo("2026-12-10"));
            Assert.That(row.PlannedStartUtc, Is.EqualTo(Now.AddMinutes(30)));
            Assert.That(row.DeviceCount, Is.EqualTo(3));
            Assert.That(row.SuccessCount, Is.EqualTo(2));
            Assert.That(row.FailureCount, Is.EqualTo(1));
            Assert.That(row.PrunedCount, Is.EqualTo(0));
            Assert.That(row.ErrorCode, Is.EqualTo("unregistered"));
        });
    }

    [Test]
    public void Accepted_WritesNoDeviceRow()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 2);
        builder.Accepted(Token(1));
        builder.Accepted(Token(2));

        var row = builder.Build(Now);

        Assert.That(row.DeviceFailures, Is.Empty);
        Assert.That(row.ErrorCode, Is.Null);
    }

    [Test]
    public void ZeroDevices_IsStillADispatch()
    {
        var row = new NotificationDispatchBuilder(Subject(), 0).Build(Now);

        Assert.That(row.DeviceCount, Is.EqualTo(0));
        Assert.That(row.SuccessCount + row.FailureCount, Is.EqualTo(0));
    }

    [Test]
    public void Failed_WritesASnapshotRow_WithoutTheToken()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 1);
        var device = Token(5);
        builder.Failed(device, "invalid-argument");

        var failure = builder.Build(Now).DeviceFailures.Single();

        Assert.Multiple(() =>
        {
            Assert.That(failure.DeviceTokenId, Is.EqualTo(5));
            Assert.That(failure.Platform, Is.EqualTo("android"));
            Assert.That(failure.AppVersion, Is.EqualTo("3.1.0"));
            Assert.That(failure.DeviceModel, Is.EqualTo("Pixel 8"));
            Assert.That(failure.OsVersion, Is.EqualTo("15"));
            Assert.That(failure.ErrorCode, Is.EqualTo("invalid-argument"));
            Assert.That(failure.Pruned, Is.False);
            // No property of the row may hold the token.
            var texts = typeof(NotificationDispatchDeviceFailure).GetProperties()
                .Where(p => p.PropertyType == typeof(string))
                .Select(p => (string)p.GetValue(failure));
            Assert.That(texts, Has.None.Contains(device.FcmToken));
        });
    }

    [Test]
    public void ErrorCode_IsTheFirstCode()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 3);
        builder.Failed(Token(1), "unregistered");
        builder.Failed(Token(2), "sender-id-mismatch");
        builder.FailedUnanswered(1, "timeout");

        var row = builder.Build(Now);

        Assert.That(row.ErrorCode, Is.EqualTo("unregistered"));
        Assert.That(row.DeviceFailures.Select(f => f.ErrorCode),
            Is.EqualTo(new[] { "unregistered", "sender-id-mismatch" }));
    }

    [Test]
    public void FailedUnanswered_CountsWithoutDeviceRows()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 500);
        builder.FailedUnanswered(500, "timeout");
        builder.FailedUnanswered(0, "ignored");
        builder.FailedUnanswered(-3, "ignored");

        var row = builder.Build(Now);

        Assert.That(row.FailureCount, Is.EqualTo(500));
        Assert.That(row.ErrorCode, Is.EqualTo("timeout"));
        Assert.That(row.DeviceFailures, Is.Empty);
    }

    [Test]
    public void Pruned_AfterFailed_MarksTheRowOnce()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 2);
        builder.Failed(Token(1), "unregistered");
        builder.Failed(Token(2), "unregistered");
        builder.Pruned(Token(1));
        builder.Pruned(Token(1));

        var row = builder.Build(Now);

        Assert.Multiple(() =>
        {
            Assert.That(row.PrunedCount, Is.EqualTo(1));
            Assert.That(row.FailureCount, Is.EqualTo(2));
            Assert.That(row.DeviceFailures.Single(f => f.DeviceTokenId == 1).Pruned, Is.True);
            Assert.That(row.DeviceFailures.Single(f => f.DeviceTokenId == 2).Pruned, Is.False);
        });
    }

    [Test]
    public void Pruned_WithoutAFailure_AddsAPrunedRow_ButNoFailure()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 1);
        builder.Pruned(Token(9));

        var row = builder.Build(Now);

        Assert.That(row.FailureCount, Is.EqualTo(0));
        Assert.That(row.PrunedCount, Is.EqualTo(1));
        Assert.That(row.ErrorCode, Is.Null);
        var failure = row.DeviceFailures.Single();
        Assert.That(failure.ErrorCode, Is.EqualTo(NotificationDispatchBuilder.PrunedErrorCode));
        Assert.That(failure.Pruned, Is.True);
    }

    [Test]
    public void NullTokens_AreCounted_WithoutRows_AndDoNotThrow()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 3);

        Assert.That(() =>
        {
            builder.Accepted(null);
            builder.Failed(null, "unregistered");
            builder.Pruned(null);
        }, Throws.Nothing);

        var row = builder.Build(Now);
        Assert.That(row.SuccessCount, Is.EqualTo(1));
        Assert.That(row.FailureCount, Is.EqualTo(1));
        Assert.That(row.PrunedCount, Is.EqualTo(1));
        Assert.That(row.DeviceFailures, Is.Empty);
    }

    [Test]
    public void Build_ReturnsANewEntityEachTime()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 1);
        builder.Failed(Token(1), "unregistered");

        var first = builder.Build(Now);
        var second = builder.Build(Now);

        Assert.That(second, Is.Not.SameAs(first));
        Assert.That(second.DeviceFailures.Single(), Is.Not.SameAs(first.DeviceFailures.Single()));
    }

    [Test]
    public void Build_ConvertsLocalAndTakesUnspecifiedAsUtc()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 0);
        var local = new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Local);

        Assert.That(builder.Build(local).DispatchedAtUtc, Is.EqualTo(local.ToUniversalTime()));
        var unspecified = builder.Build(new DateTime(2026, 12, 10, 9, 0, 0, DateTimeKind.Unspecified)).DispatchedAtUtc;
        Assert.That(unspecified.Kind, Is.EqualTo(DateTimeKind.Utc));
        Assert.That(unspecified.Hour, Is.EqualTo(9));
    }

    [Test]
    public void Constructor_RejectsANullSubject_AndClampsANegativeDeviceCount()
    {
        Assert.That(() => new NotificationDispatchBuilder(null, 1), Throws.ArgumentNullException);
        Assert.That(new NotificationDispatchBuilder(Subject(), -1).DeviceCount, Is.EqualTo(0));
    }

    [Test]
    public void LongSnapshotsAndAppId_AreCutToTheColumns()
    {
        var subject = Subject() with { AppId = new string('a', 40), PlanDayKey = "2026-12-10-extra" };
        var device = Token(1);
        device.DeviceModel = new string('m', 300);
        var builder = new NotificationDispatchBuilder(subject, 1);
        builder.Failed(device, "unregistered");

        var row = builder.Build(Now);

        Assert.That(row.AppId, Has.Length.EqualTo(32));
        Assert.That(row.PlanDayKey, Is.EqualTo("2026-12-10"));
        Assert.That(row.DeviceFailures.Single().DeviceModel, Has.Length.EqualTo(128));
    }

    [TestCase(null, "unknown")]
    [TestCase("", "unknown")]
    [TestCase("   ", "unknown")]
    [TestCase(" unregistered ", "unregistered")]
    [TestCase("sender-id-mismatch", "sender-id-mismatch")]
    [TestCase("send  error\nretry", "send error retry")]
    public void SanitizeErrorCode_NormalisesCodes(string input, string expected)
    {
        Assert.That(NotificationDispatchBuilder.SanitizeErrorCode(input), Is.EqualTo(expected));
    }

    [Test]
    public void SanitizeErrorCode_RedactsTokenShapedText()
    {
        var code = NotificationDispatchBuilder.SanitizeErrorCode("bad token " + TokenLike + " rejected");

        Assert.That(code, Does.Not.Contain(TokenLike));
        Assert.That(code, Is.EqualTo("bad token [redacted] rejected"));
    }

    [Test]
    public void SanitizeErrorCode_CutsTo64Characters()
    {
        var code = NotificationDispatchBuilder.SanitizeErrorCode(string.Join(" ", Enumerable.Repeat("word", 40)));

        Assert.That(code, Has.Length.EqualTo(NotificationDispatchBuilder.MaxErrorCodeLength));
    }

    [Test]
    public void Failed_StoresTheSanitizedCode()
    {
        var builder = new NotificationDispatchBuilder(Subject(), 1);
        builder.Failed(Token(1), TokenLike);

        var row = builder.Build(Now);

        Assert.That(row.ErrorCode, Is.EqualTo("[redacted]"));
        Assert.That(row.DeviceFailures.Single().ErrorCode, Is.EqualTo("[redacted]"));
    }

    [Test]
    public void Build_WithoutTextOrSubject_LeavesThemNull()
    {
        var row = new NotificationDispatchBuilder(Subject(), 1).Build(Now);

        Assert.Multiple(() =>
        {
            Assert.That(row.Title, Is.Null);
            Assert.That(row.Body, Is.Null);
            Assert.That(row.SubjectType, Is.Null);
            Assert.That(row.SubjectId, Is.Null);
        });
    }

    [Test]
    public void WithText_AndWithSubject_AreCopiedToTheRow()
    {
        var builder = new NotificationDispatchBuilder(Subject(NotificationDispatchKind.AdhocReminder), 1)
            .WithText("  Kontrol af nødbelysning ", "Påmindelse: Opgaven har deadline 10-12-2026\n")
            .WithSubject(NotificationDispatchSubjectType.AdhocTask, 812);

        var row = builder.Build(Now);

        Assert.Multiple(() =>
        {
            Assert.That(row.Title, Is.EqualTo("Kontrol af nødbelysning"));
            Assert.That(row.Body, Is.EqualTo("Påmindelse: Opgaven har deadline 10-12-2026"));
            Assert.That(row.SubjectType, Is.EqualTo(NotificationDispatchSubjectType.AdhocTask));
            Assert.That(row.SubjectId, Is.EqualTo(812));
        });
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void WithText_Blank_IsNull(string blank)
    {
        var row = new NotificationDispatchBuilder(Subject(), 1).WithText(blank, blank).Build(Now);

        Assert.That(row.Title, Is.Null);
        Assert.That(row.Body, Is.Null);
    }

    [Test]
    public void WithText_CutsToTheColumnLengths()
    {
        var row = new NotificationDispatchBuilder(Subject(), 1)
            .WithText(new string('t', 300), new string('b', 600)).Build(Now);

        Assert.That(row.Title, Is.EqualTo(new string('t', NotificationDispatchBuilder.MaxTitleLength)));
        Assert.That(row.Body, Is.EqualTo(new string('b', NotificationDispatchBuilder.MaxBodyLength)));
    }

    [Test]
    public void WithText_NeverSplitsASurrogatePair()
    {
        // 254 characters, then an emoji (two UTF-16 units) straddling the 255 limit.
        var title = new string('a', 254) + "\U0001F416" + "tail";

        var row = new NotificationDispatchBuilder(Subject(), 1).WithText(title, null).Build(Now);

        Assert.That(row.Title, Is.EqualTo(new string('a', 254)));
        Assert.That(char.IsHighSurrogate(row.Title[^1]), Is.False);
    }

    [Test]
    public void WithText_ALaterCallReplacesBoth()
    {
        var row = new NotificationDispatchBuilder(Subject(), 1)
            .WithText("first", "first body").WithText("second", null).Build(Now);

        Assert.That((row.Title, row.Body), Is.EqualTo(("second", (string)null)));
    }

    [Test]
    public void WithText_IsNotSanitizedLikeAnErrorCode()
    {
        // Pushed text is stored as shown: a 40+ character word is not taken for a token.
        var longWord = new string('x', 45);

        var row = new NotificationDispatchBuilder(Subject(), 1).WithText(longWord, longWord).Build(Now);

        Assert.That(row.Title, Is.EqualTo(longWord));
    }
}
