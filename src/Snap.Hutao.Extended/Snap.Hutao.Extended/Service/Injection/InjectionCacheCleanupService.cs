// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Diagnostics;
using Snap.Hutao.Extended.Service.Injection;

namespace Snap.Hutao.Extended.Service.Injection;

[Service(ServiceLifetime.Singleton)]
public sealed class InjectionCacheCleanupService
{
    public static readonly TimeSpan StartupDelay = TimeSpan.FromMinutes(10);

    private int started;

    public void Start()
    {
        if (Interlocked.Exchange(ref started, 1) is not 0)
        {
            return;
        }

        XamlApplicationLifetime.ShutdownToken.Register(static () => InjectionCacheManager.TryCleanupAll());
        RunAsync().SafeForget();
    }

    private async Task RunAsync()
    {
        try
        {
            await Task.Delay(StartupDelay, XamlApplicationLifetime.ShutdownToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!XamlApplicationLifetime.Exiting)
        {
            if (InjectionCacheManager.TryCleanupAll())
            {
                return;
            }

            try
            {
                await Task.Delay(TimeSpan.FromMinutes(1), XamlApplicationLifetime.ShutdownToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }
}
