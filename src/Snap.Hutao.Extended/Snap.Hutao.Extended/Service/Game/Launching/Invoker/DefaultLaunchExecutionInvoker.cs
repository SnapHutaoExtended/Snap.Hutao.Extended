// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.Game.Launching.Handler;

namespace Snap.Hutao.Extended.Service.Game.Launching.Invoker;

public sealed class DefaultLaunchExecutionInvoker : AbstractLaunchExecutionInvoker
{
    public DefaultLaunchExecutionInvoker()
    {
        Handlers =
        [
            new LaunchExecutionGameLifeCycleHandler(resume: false),
            new LaunchExecutionChannelOptionsHandler(),
            new LaunchExecutionGameResourceHandler(convertOnly: false),
            new LaunchExecutionGameIdentityHandler(),
            new LaunchExecutionWindowsHDRHandler(),
            new LaunchExecutionContentDeliveryHandler(),
            new LaunchExecutionGameProcessStartHandler(),
            new LaunchExecutionGameIslandHandler(resume: false),
            new LaunchExecutionOverlayHandler(),
            new LaunchExecutionStarwardPlayTimeStatisticsHandler(),
            new LaunchExecutionBetterGenshinImpactAutomationHandler(),
            new LaunchExecutionCloseWindowHandler(),
        ];
    }
}
