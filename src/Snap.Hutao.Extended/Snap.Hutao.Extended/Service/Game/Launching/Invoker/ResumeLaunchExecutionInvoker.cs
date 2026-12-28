// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Diagnostics;
using Snap.Hutao.Extended.Service.Game.Launching.Context;
using Snap.Hutao.Extended.Service.Game.Launching.Handler;

namespace Snap.Hutao.Extended.Service.Game.Launching.Invoker;

public sealed class ResumeLaunchExecutionInvoker : AbstractLaunchExecutionInvoker
{
    public ResumeLaunchExecutionInvoker()
    {
        Handlers =
        [
            new LaunchExecutionGameLifeCycleHandler(resume: true),
            new LaunchExecutionGameIslandHandler(resume: true),
            new LaunchExecutionOverlayHandler()
        ];
    }

    protected override IProcess? CreateProcess(BeforeLaunchExecutionContext context)
    {
        context.TryGetOption(LaunchExecutionOptionsKey.RunningProcess, out IProcess? process);
        return process;
    }
}