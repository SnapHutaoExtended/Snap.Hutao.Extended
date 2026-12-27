// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core;
using Snap.Hutao.Extended.Core.ExceptionService;
using Snap.Hutao.Extended.Core.LifeCycle.InterProcess.Yae;
using Snap.Hutao.Extended.Service.Game.Island;
using Snap.Hutao.Extended.Service.Game.Launching.Context;
using Snap.Hutao.Extended.Service.Yae.Achievement;
using Snap.Hutao.Extended.Win32;
using Snap.Hutao.Extended.Win32.Foundation;
using System.IO;

namespace Snap.Hutao.Extended.Service.Game.Launching.Handler;

public sealed class LaunchExecutionYaeNamedPipeHandler : AbstractLaunchExecutionHandler
{
    private readonly TargetNativeConfiguration config;
    private readonly YaeDataArrayReceiver receiver;
    private readonly YaeDataRequest request;

    public LaunchExecutionYaeNamedPipeHandler(TargetNativeConfiguration config, YaeDataArrayReceiver receiver, YaeDataRequest request)
    {
        this.config = config;
        this.receiver = receiver;
        this.request = request;
    }

    public override ValueTask BeforeAsync(BeforeLaunchExecutionContext context)
    {
        // Report unmet prerequisites before creating a game process. The
        // execution-time checks still protect against settings changing mid-launch.
        HutaoException.NotSupportedIf(!HutaoRuntime.IsProcessElevated, SH.ServiceGameLaunchingHandlerEmbeddedYaeClientNotElevated);
        HutaoException.NotSupportedIf(!context.LaunchOptions.IsEmbeddedYaeConsentGranted.Value, SH.ServiceGameLaunchingHandlerEmbeddedYaeIslandNotEnabled);
        return ValueTask.CompletedTask;
    }

    public override async ValueTask ExecuteAsync(LaunchExecutionContext context)
    {
        if (!HutaoRuntime.IsProcessElevated)
        {
            context.Process.Kill();
            HutaoException.NotSupported(SH.ServiceGameLaunchingHandlerEmbeddedYaeClientNotElevated);
        }

        if (!context.LaunchOptions.IsEmbeddedYaeConsentGranted.Value)
        {
            context.Process.Kill();
            HutaoException.NotSupported(SH.ServiceGameLaunchingHandlerEmbeddedYaeIslandNotEnabled);
            return;
        }

        string dataFolderYaePath = Path.Combine(HutaoRuntime.DataDirectory, "YaeAchievementLib.dll");
        InstalledLocation.CopyFileFromApplicationUri("ms-appx:///YaeAchievementLib.dll", dataFolderYaePath);

        try
        {
            DllInjectionUtilities.InjectUsingRemoteThread(dataFolderYaePath, "YaeMain", context.Process.Id);
        }
        catch (Exception ex)
        {
            // Windows Defender Application Control
            if (HutaoNative.IsWin32(ex.HResult, WIN32_ERROR.ERROR_SYSTEM_INTEGRITY_POLICY_VIOLATION))
            {
                context.Process.Kill();
                throw HutaoException.Throw(SH.ServiceGameLaunchingHandlerEmbeddedYaeErrorSystemIntegrityPolicyViolation);
            }

            throw;
        }

        try
        {
#pragma warning disable CA2007
            await using (YaeNamedPipeServer server = new(context.ServiceProvider, context.Process, config, request))
#pragma warning restore CA2007
            {
                receiver.Array = await server.GetDataArrayAsync().ConfigureAwait(false);
            }
        }
        catch (Exception)
        {
            context.Process.Kill();
            throw;
        }
    }
}
