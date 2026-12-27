// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Core.Logging;

public static class LoggerFactoryExtension
{
    public static IDisposable InitializeSentry()
    {
        // Existing diagnostic calls must stay local even if a DSN is set in the environment.
        return SentrySdk.Init(static options =>
        {
            options.Dsn = string.Empty;
            options.AutoSessionTracking = false;
            options.DisableWinUiUnhandledExceptionIntegration();
        });
    }
}
