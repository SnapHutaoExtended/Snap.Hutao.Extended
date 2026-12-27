// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Diagnostics;
using Snap.Hutao.Extended.Core.LifeCycle.InterProcess.Yae;
using Snap.Hutao.Extended.Service.Game.Launching.Context;
using Snap.Hutao.Extended.Service.Game.Launching.Handler;
using Snap.Hutao.Extended.Service.Yae.Achievement;

namespace Snap.Hutao.Extended.Service.Game.Launching.Invoker;

public sealed class YaeLaunchExecutionInvoker : AbstractLaunchExecutionInvoker
{
    public YaeLaunchExecutionInvoker(TargetNativeConfiguration config, YaeDataArrayReceiver receiver, YaeDataRequest request)
    {
        Handlers =
        [
            new LaunchExecutionGameLifeCycleHandler(resume: false),
            new LaunchExecutionChannelOptionsHandler(),
            new LaunchExecutionGameResourceHandler(false),
            new LaunchExecutionGameIdentityHandler(),
            new LaunchExecutionGameProcessStartHandler(),
            new LaunchExecutionYaeNamedPipeHandler(config, receiver, request),
        ];
    }

    protected override IProcess? CreateProcess(BeforeLaunchExecutionContext beforeContext)
    {
        return GameProcessFactory.CreateForEmbeddedYae(beforeContext);
    }
}