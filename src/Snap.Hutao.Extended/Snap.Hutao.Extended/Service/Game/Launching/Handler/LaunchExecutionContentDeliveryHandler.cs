// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core;
using Snap.Hutao.Extended.Core.ExceptionService;
using Snap.Hutao.Extended.Service.Game.Launching.Context;
using Snap.Hutao.Extended.Service.Git;

namespace Snap.Hutao.Extended.Service.Game.Launching.Handler;

// FullTrust and Island belong to the normal game launcher. Embedded Yae
// ships its own library and does not consume this repository.
public sealed class LaunchExecutionContentDeliveryHandler : AbstractLaunchExecutionHandler
{
    public override async ValueTask BeforeAsync(BeforeLaunchExecutionContext context)
    {
        if (context.LaunchOptions.IsIslandEnabled.Value || !HutaoRuntime.IsProcessElevated)
        {
            (bool result, _) = await context.ServiceProvider
                .GetRequiredService<IGitRepositoryService>()
                .EnsureRepositoryAsync("Snap.ContentDelivery")
                .ConfigureAwait(false);

            HutaoException.ThrowIfNot(result, SH.ServiceGameLaunchingHandlerGameProcessStartRepositorySyncFailed);
        }
    }
}
