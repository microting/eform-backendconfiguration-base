// Copyright (c) 2007 - 2026 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.EformBackendConfigurationBase.Infrastructure.Data.Factories;

using System;
using System.Data.Common;
using System.Threading;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Contexts for <see cref="Helpers.NotificationSendLog"/>: plain, short-lived contexts of their own,
/// so writing the log never shares a sender's context, pooled context or change tracker. No
/// interceptors (a log write raises no live-feed events), no retry strategy (the logger has its own
/// short time limit) and a 15 s connect and command timeout.
/// <para>
/// Server version: pass the host's when it has one (no detection at all). Otherwise it is detected
/// once, with a connect timeout within the log's write time limit, and the success is cached. A
/// failed detection is retried, but at most once per <see cref="DetectionRetryDelay"/>: calls in
/// between, and calls while another thread is detecting, fail at once instead of each blocking a
/// pool thread on a database that is down.
/// </para>
/// </summary>
public sealed class NotificationLogContextFactory : IDbContextFactory<BackendConfigurationPnDbContext>
{
    /// <summary>Connect and command timeout of the log's contexts.</summary>
    public const int TimeoutSeconds = 15;

    /// <summary>Connect timeout of the one-off version detection (below the log's 5 s write limit).</summary>
    internal const int DetectionTimeoutSeconds = 4;

    /// <summary>Least time between two detection attempts after a failure.</summary>
    internal static readonly TimeSpan DetectionRetryDelay = TimeSpan.FromSeconds(30);

    // MySqlConnector's spellings of the two timeouts; removed so the log's values are the only ones.
    private static readonly string[] TimeoutAliases =
    [
        "Connection Timeout", "Connect Timeout", "ConnectionTimeout",
        "Default Command Timeout", "Command Timeout", "DefaultCommandTimeout"
    ];

    private readonly string _dbAddress;
    private readonly string _detectionDbAddress;
    private DbContextOptions<BackendConfigurationPnDbContext> _options;
    private int _detecting;
    private long _nextDetectionTicks;

    /// <param name="connectionString">The plugin database's connection string.</param>
    /// <param name="serverVersion">The server version, when the host already knows it; null to detect it.</param>
    public NotificationLogContextFactory(string connectionString, ServerVersion serverVersion = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        _dbAddress = WithTimeouts(connectionString, TimeoutSeconds);
        _detectionDbAddress = WithTimeouts(connectionString, DetectionTimeoutSeconds);
        if (serverVersion != null)
        {
            _options = OptionsFor(serverVersion);
        }
    }

    public BackendConfigurationPnDbContext CreateDbContext() =>
        new(Volatile.Read(ref _options) ?? Detect());

    private DbContextOptions<BackendConfigurationPnDbContext> Detect()
    {
        if (Environment.TickCount64 < Interlocked.Read(ref _nextDetectionTicks)
            || Interlocked.CompareExchange(ref _detecting, 1, 0) != 0)
        {
            throw new InvalidOperationException(
                "The database server version is not known yet; detection failed recently or is in progress.");
        }

        try
        {
            var options = Volatile.Read(ref _options);
            if (options != null)
            {
                return options;
            }

            try
            {
                options = OptionsFor(ServerVersion.AutoDetect(_detectionDbAddress));
            }
            catch
            {
                Interlocked.Exchange(ref _nextDetectionTicks,
                    Environment.TickCount64 + (long)DetectionRetryDelay.TotalMilliseconds);
                throw;
            }

            Volatile.Write(ref _options, options);
            return options;
        }
        finally
        {
            Volatile.Write(ref _detecting, 0);
        }
    }

    private DbContextOptions<BackendConfigurationPnDbContext> OptionsFor(ServerVersion serverVersion) =>
        new DbContextOptionsBuilder<BackendConfigurationPnDbContext>()
            .UseMySql(_dbAddress, serverVersion)
            .Options;

    private static string WithTimeouts(string address, int seconds)
    {
        var builder = new DbConnectionStringBuilder { ConnectionString = address };
        foreach (var alias in TimeoutAliases)
        {
            builder.Remove(alias);
        }

        builder["Connection Timeout"] = seconds;
        builder["Default Command Timeout"] = seconds;
        return builder.ConnectionString;
    }
}
