// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Setting;
using System.IO;
using System.Net.Http;

namespace Snap.Hutao.Extended.Core.Logging;

internal static class CrashSummary
{
    private const string ConsentKey = "CrashSummaryOptInV1";
    private static readonly CrashSummaryQueue Queue = new(Path.Combine(HutaoRuntime.LocalCacheDirectory, "pending-crash-summary"));

    public static bool Enabled
    {
        get => Queue.Enabled;
        set
        {
            if (value != Queue.Enabled)
            {
                LocalSetting.Set(ConsentKey, value);
                Queue.Enabled = value;
            }
        }
    }

    public static void Initialize()
    {
        try
        {
            Queue.Enabled = LocalSetting.Get(ConsentKey, false);
            if (Enabled)
            {
                _ = Task.Run(FlushAsync);
            }
        }
        catch (Exception)
        {
            Queue.Enabled = false;
        }
    }

    public static void Record(Exception error)
    {
        Queue.Record(error, HutaoRuntime.Version, OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000) ? 11 : 10);
    }

    private static async Task FlushAsync()
    {
        using HttpClient client = new(new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseCookies = false,
            ActivityHeadersPropagator = null,
        });
        await Queue.FlushAsync(client).ConfigureAwait(false);
    }
}
