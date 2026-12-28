// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.Game.Island;
using Snap.Hutao.Extended.Service.Game.Launching.Context;
using Snap.Hutao.Extended.Service.Injection;
using Snap.Hutao.Extended.Service.Notification;

namespace Snap.Hutao.Extended.Service.Game.Launching.Handler;

public sealed class LaunchExecutionGameIslandHandler : AbstractLaunchExecutionHandler
{
    private readonly bool resume;
    private GameIslandInterop? interop;

    public LaunchExecutionGameIslandHandler(bool resume)
    {
        this.resume = resume;
    }

    public override async ValueTask BeforeAsync(BeforeLaunchExecutionContext context)
    {
        if (!context.LaunchOptions.IsIslandEnabled.Value)
        {
            return;
        }

        InjectionAccessService accessService = context.ServiceProvider.GetRequiredService<InjectionAccessService>();
        if (resume)
        {
            await accessService.RefreshAsync().ConfigureAwait(false);
            if (!accessService.CanEnable)
            {
                context.Messenger.Send(InfoBarMessage.Warning(SH.ServiceGameIslandInjectionUnavailable));
                return;
            }

            interop = new(resume: true);
            await interop.BeforeAsync(context).ConfigureAwait(false);
            return;
        }

        interop = new(resume: false);
        if (!await interop.BeforeAsync(context).ConfigureAwait(false))
        {
            interop = null;
            context.Messenger.Send(InfoBarMessage.Warning(SH.ServiceGameIslandInjectionUnavailable));
        }
    }

    public override ValueTask ExecuteAsync(LaunchExecutionContext context)
    {
        if (!context.LaunchOptions.IsIslandEnabled.Value || interop is null)
        {
            return ValueTask.CompletedTask;
        }

        ExecuteCoreAsync(context).SafeForget();
        return ValueTask.CompletedTask;
    }

    private async ValueTask ExecuteCoreAsync(LaunchExecutionContext context)
    {
        InjectionAccessService accessService = context.ServiceProvider.GetRequiredService<InjectionAccessService>();
        try
        {
            ArgumentNullException.ThrowIfNull(interop);

            await context.TaskContext.SwitchToMainThreadAsync();
            GameLifeCycle.IsIslandConnected.Value = true;

            await context.TaskContext.SwitchToBackgroundAsync();
            await interop.WaitForExitAsync(context).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            context.Messenger.Send(InfoBarMessage.Error(ex));
            context.Process.Kill();
        }
        finally
        {
            accessService.ReleasePrepared(interop?.Prepared);
            await context.TaskContext.SwitchToMainThreadAsync();
            GameLifeCycle.IsIslandConnected.Value = false;
        }
    }
}
