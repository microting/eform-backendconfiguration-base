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

namespace Microting.EformBackendConfigurationBase.Infrastructure.Helpers;

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Data.Entities;
using Enum;

/// <summary>
/// What one send is about: the message kind, the sending process, the app (Firebase project) and the
/// worker site whose devices are targeted, plus optional task snapshot fields. Never a token. The
/// pushed text and the entity the push is about go on the builder
/// (<see cref="NotificationDispatchBuilder.WithText"/>, <see cref="NotificationDispatchBuilder.WithSubject"/>).
/// </summary>
public sealed record NotificationDispatchSubject(
    NotificationDispatchKind Kind,
    NotificationSender Sender,
    string AppId,
    int SdkSiteId,
    long? TaskNotificationId = null,
    int? PropertyId = null,
    int? AreaRulePlanningId = null,
    string PlanDayKey = null,
    DateTime? PlannedStartUtc = null);

/// <summary>
/// Collects one send's per-token results inside the sender's token loop, with no I/O; hand it to
/// <see cref="INotificationSendLog.RecordAsync"/> once, after the loop. Not thread-safe: one builder
/// per send, filled by one loop.
/// <para>
/// Only failures and prunes become device rows, holding the DeviceTokens.Id and a snapshot of
/// platform, app version, model and OS version, never the FCM token. Error codes are cut to 64
/// characters and anything token-shaped in them is replaced (a run of 40 or more token characters becomes <c>[redacted]</c>).
/// None of the methods throws on bad input (a null token is counted without a device row), so a
/// sender's loop is never broken by the log, except the constructor on a null subject.
/// </para>
/// </summary>
public sealed class NotificationDispatchBuilder
{
    /// <summary>Length of the ErrorCode columns.</summary>
    internal const int MaxErrorCodeLength = 64;

    /// <summary>The code stored when a sender gives none.</summary>
    internal const string UnknownErrorCode = "unknown";

    /// <summary>The AppId stored when a sender gives none.</summary>
    internal const string UnknownAppId = "unknown";

    /// <summary>Length of NotificationDispatches.Title.</summary>
    public const int MaxTitleLength = 255;

    /// <summary>Length of NotificationDispatches.Body.</summary>
    public const int MaxBodyLength = 500;

    /// <summary>The code of a device row created by <see cref="Pruned"/> without an earlier failure.</summary>
    internal const string PrunedErrorCode = "pruned";

    private const string Redacted = "[redacted]";

    // An FCM registration token is ~150 characters of [A-Za-z0-9_-] with a ':'; an access token,
    // installation id or JWT is similar. No error code is a 40-character run without a space.
    private static readonly Regex TokenShaped = new(
        @"[A-Za-z0-9_\-:.=+/]{40,}", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private static readonly Regex Whitespace = new(@"\s+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly List<NotificationDispatchDeviceFailure> _failures = new();
    private readonly Dictionary<int, NotificationDispatchDeviceFailure> _failuresByTokenId = new();

    /// <param name="subject">What is sent to whom.</param>
    /// <param name="deviceCount">Tokens targeted; 0 when the site has no usable device (still logged).</param>
    /// <exception cref="ArgumentNullException"><paramref name="subject"/> is null.</exception>
    public NotificationDispatchBuilder(NotificationDispatchSubject subject, int deviceCount)
    {
        Subject = subject ?? throw new ArgumentNullException(nameof(subject));
        DeviceCount = Math.Max(0, deviceCount);
    }

    public NotificationDispatchSubject Subject { get; }

    public int DeviceCount { get; }

    public int SuccessCount { get; private set; }

    public int FailureCount { get; private set; }

    public int PrunedCount { get; private set; }

    /// <summary>The first error code of the send, sanitized; null while nothing failed.</summary>
    public string ErrorCode { get; private set; }

    /// <summary>The device rows collected so far (failures and prunes only).</summary>
    public IReadOnlyList<NotificationDispatchDeviceFailure> DeviceFailures => _failures;

    /// <summary>The pushed title, trimmed and cut to <see cref="MaxTitleLength"/>; null when not given.</summary>
    public string Title { get; private set; }

    /// <summary>The pushed body, trimmed and cut to <see cref="MaxBodyLength"/>; null when not given.</summary>
    public string Body { get; private set; }

    /// <summary>What <see cref="SubjectId"/> points at; null until <see cref="WithSubject"/>.</summary>
    public NotificationDispatchSubjectType? SubjectType { get; private set; }

    /// <summary>The id of the entity the push is about; null until <see cref="WithSubject"/>.</summary>
    public int? SubjectId { get; private set; }

    /// <summary>
    /// The visible title and body the devices were sent, as the worker saw them. Each is trimmed, cut
    /// to its column length (never inside a surrogate pair) and stored as null when blank. A later call
    /// replaces both. Never throws.
    /// </summary>
    public NotificationDispatchBuilder WithText(string title, string body)
    {
        Title = SnapshotText(title, MaxTitleLength);
        Body = SnapshotText(body, MaxBodyLength);
        return this;
    }

    /// <summary>The entity the push is about; a later call replaces it. Never throws.</summary>
    public NotificationDispatchBuilder WithSubject(NotificationDispatchSubjectType? type, int? id)
    {
        SubjectType = type;
        SubjectId = id;
        return this;
    }

    /// <summary>Firebase accepted the message for this token.</summary>
    public void Accepted(DeviceToken token) => SuccessCount++;

    /// <summary>Firebase answered for this token with an error (e.g. <c>unregistered</c>).</summary>
    public void Failed(DeviceToken token, string errorCode)
    {
        var code = SanitizeErrorCode(errorCode);
        FailureCount++;
        ErrorCode ??= code;
        if (token != null && !_failuresByTokenId.ContainsKey(token.Id))
        {
            AddRow(token, code);
        }
    }

    /// <summary>
    /// A whole call failed (timeout, authentication, a 500-token chunk rejected at once): no per-token
    /// answer, so the tokens are counted as failed without device rows.
    /// </summary>
    public void FailedUnanswered(int tokenCount, string errorCode)
    {
        if (tokenCount <= 0)
        {
            return;
        }

        FailureCount += tokenCount;
        ErrorCode ??= SanitizeErrorCode(errorCode);
    }

    /// <summary>The send soft-deleted this token; marks its failure row (or adds one).</summary>
    public void Pruned(DeviceToken token)
    {
        if (token == null)
        {
            PrunedCount++;
            return;
        }

        // A prune without an earlier failure is not expected; keep the device visible anyway.
        if (!_failuresByTokenId.TryGetValue(token.Id, out var row))
        {
            row = AddRow(token, PrunedErrorCode);
        }

        if (!row.Pruned)
        {
            row.Pruned = true;
            PrunedCount++;
        }
    }

    /// <summary>
    /// The dispatch row with its device rows, as of <paramref name="dispatchedAtUtc"/>. A new entity on
    /// every call. A Local time is converted to UTC; an Unspecified one is taken as UTC.
    /// </summary>
    public NotificationDispatch Build(DateTime dispatchedAtUtc)
    {
        var dispatch = new NotificationDispatch
        {
            DispatchedAtUtc = AsUtc(dispatchedAtUtc),
            Kind = Subject.Kind,
            Sender = Subject.Sender,
            AppId = AppIdOf(Subject),
            SdkSiteId = Subject.SdkSiteId,
            TaskNotificationId = Subject.TaskNotificationId,
            PropertyId = Subject.PropertyId,
            AreaRulePlanningId = Subject.AreaRulePlanningId,
            PlanDayKey = Truncate(Subject.PlanDayKey, 10),
            PlannedStartUtc = Subject.PlannedStartUtc is { } start ? AsUtc(start) : null,
            DeviceCount = DeviceCount,
            SuccessCount = SuccessCount,
            FailureCount = FailureCount,
            PrunedCount = PrunedCount,
            ErrorCode = ErrorCode,
            Title = Title,
            Body = Body,
            SubjectType = SubjectType,
            SubjectId = SubjectId
        };
        foreach (var failure in _failures)
        {
            dispatch.DeviceFailures.Add(new NotificationDispatchDeviceFailure
            {
                DeviceTokenId = failure.DeviceTokenId,
                Platform = failure.Platform,
                AppVersion = failure.AppVersion,
                DeviceModel = failure.DeviceModel,
                OsVersion = failure.OsVersion,
                ErrorCode = failure.ErrorCode,
                Pruned = failure.Pruned
            });
        }

        return dispatch;
    }

    /// <summary>
    /// An error code fit to store: trimmed, whitespace collapsed, anything token-shaped (a run of 40 or
    /// more token characters) replaced by <c>[redacted]</c>, cut to 64 characters. Null or blank gives
    /// <see cref="UnknownErrorCode"/>.
    /// </summary>
    internal static string SanitizeErrorCode(string errorCode)
    {
        if (string.IsNullOrWhiteSpace(errorCode))
        {
            return UnknownErrorCode;
        }

        var scrubbed = Whitespace.Replace(TokenShaped.Replace(errorCode.Trim(), Redacted), " ");
        return Truncate(scrubbed, MaxErrorCodeLength);
    }

    private NotificationDispatchDeviceFailure AddRow(DeviceToken token, string code)
    {
        var row = new NotificationDispatchDeviceFailure
        {
            DeviceTokenId = token.Id,
            Platform = Truncate(token.Platform, 50),
            AppVersion = Truncate(token.AppVersion, 32),
            DeviceModel = Truncate(token.DeviceModel, 128),
            OsVersion = Truncate(token.OsVersion, 64),
            ErrorCode = code
        };
        _failures.Add(row);
        _failuresByTokenId[token.Id] = row;
        return row;
    }

    internal static string AppIdOf(NotificationDispatchSubject subject) =>
        string.IsNullOrWhiteSpace(subject.AppId) ? UnknownAppId : Truncate(subject.AppId.Trim(), 32);

    internal static DateTime AsUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    /// <summary>Trimmed, cut to <paramref name="maxLength"/> without splitting a surrogate pair; null when blank.</summary>
    internal static string SnapshotText(string value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var text = value.Trim();
        if (text.Length <= maxLength)
        {
            return text;
        }

        var cut = char.IsHighSurrogate(text[maxLength - 1]) ? maxLength - 1 : maxLength;
        return text[..cut].TrimEnd();
    }

    private static string Truncate(string value, int maxLength) =>
        value == null || value.Length <= maxLength ? value : value[..maxLength];
}
