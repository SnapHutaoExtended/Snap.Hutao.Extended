// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;

namespace Snap.Hutao.Extended.Core.Logging;

internal sealed class CrashSummaryQueue(string path)
{
    private readonly object syncRoot = new();
    private CancellationTokenSource? pending;
    private bool enabled;

    public bool Enabled
    {
        get
        {
            lock (syncRoot)
            {
                return enabled;
            }
        }

        set
        {
            lock (syncRoot)
            {
                enabled = value;
                if (!enabled)
                {
                    pending?.Cancel();
                    Clear();
                }
            }
        }
    }

    public void Record(Exception error, Version version, int windows)
    {
        lock (syncRoot)
        {
            if (!enabled || !Valid(version, windows))
            {
                return;
            }

            try
            {
                int category = error switch
                {
                    DbException => 1,
                    HttpRequestException => 2,
                    IOException or UnauthorizedAccessException => 3,
                    OutOfMemoryException => 4,
                    COMException => 5,
                    InvalidOperationException => 6,
                    NullReferenceException => 7,
                    _ => 0,
                };
                File.WriteAllText(path, FormattableString.Invariant($"{version.ToString(3)}|{windows}|{category}"));
            }
            catch (Exception)
            {
                // Never replace the original crash with a reporting error.
            }
        }
    }

    public async Task FlushAsync(HttpClient client)
    {
        try
        {
            using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(6));
            Task<HttpResponseMessage> send;
            lock (syncRoot)
            {
                if (!enabled || pending is not null || Take() is not { } body)
                {
                    return;
                }

                pending = timeout;
                send = PostAsync(client, body, timeout.Token);
            }

            try
            {
                using HttpResponseMessage response = await send.ConfigureAwait(false);
            }
            finally
            {
                lock (syncRoot)
                {
                    pending = null;
                }
            }
        }
        catch (Exception)
        {
            // Best effort, without retries, redirects or an effect on startup.
        }
    }

    private static bool Valid(Version version, int windows)
    {
        return version is { Major: 2, Minor: >= 0 and <= 99, Build: >= 0 and <= 999 } && windows is 10 or 11;
    }

    private static async Task<HttpResponseMessage> PostAsync(HttpClient client, byte[] body, CancellationToken token)
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "https://hutao.dakang233.com/HutaoLog/Summary");
        request.Content = new ByteArrayContent(body);
        request.Content.Headers.ContentType = new("application/json");
        return await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
    }

    private byte[]? Take()
    {
        FileInfo file = new(path);
        if (!file.Exists || file.Length is 0)
        {
            return null;
        }

        TimeSpan age = DateTime.UtcNow - file.LastWriteTimeUtc;
        if (file.Length > 48 || age < TimeSpan.Zero || age > TimeSpan.FromDays(7))
        {
            Clear();
            return null;
        }

        string[] parts = File.ReadAllText(path).Split('|');
        File.WriteAllText(path, string.Empty);
        if (parts.Length != 3 || !Version.TryParse(parts[0], out Version? version)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int windows)
            || !Valid(version, windows) || parts[2] is not [>= '0' and <= '7'])
        {
            return null;
        }

        using MemoryStream stream = new();
        using (Utf8JsonWriter writer = new(stream))
        {
            writer.WriteStartObject();
            writer.WriteBoolean("consent", true);
            writer.WriteString("version", version.ToString(3));
            writer.WriteNumber("windows", windows);
            writer.WriteNumber("category", parts[2][0] - '0');
            writer.WriteEndObject();
        }

        return stream.ToArray();
    }

    private void Clear()
    {
        try
        {
            if (File.Exists(path))
            {
                File.WriteAllText(path, string.Empty);
            }
        }
        catch (Exception)
        {
            // Disabling still takes effect when the local cache is unavailable.
        }
    }
}
