// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.Game.Launching.Context;

namespace Snap.Hutao.Extended.Service.Game.Island;

public interface IGameIslandInterop
{
    ValueTask<bool> BeforeAsync(BeforeLaunchExecutionContext context);

    ValueTask WaitForExitAsync(LaunchExecutionContext context, CancellationToken token = default);
}