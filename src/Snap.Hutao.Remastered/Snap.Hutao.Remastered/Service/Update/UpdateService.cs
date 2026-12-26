// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Remastered.Core;
using Snap.Hutao.Remastered.Core.Diagnostics;
using Snap.Hutao.Remastered.Core.LifeCycle;
using Snap.Hutao.Remastered.Core.Setting;
using Snap.Hutao.Remastered.Factory.ContentDialog;
using Snap.Hutao.Remastered.Service.Notification;
using Snap.Hutao.Remastered.Web;
using Snap.Hutao.Remastered.Web.Hutao;
using Snap.Hutao.Remastered.Web.Hutao.Response;
using Snap.Hutao.Remastered.Web.Response;
using System.IO;
using System.Net.Http;
using System.Xml.Linq;
using Windows.ApplicationModel;
using Windows.Management.Deployment;

namespace Snap.Hutao.Remastered.Service.Update;

[Service(ServiceLifetime.Singleton, typeof(IUpdateService))]
public sealed partial class UpdateService : IUpdateService
{
    private const string AppInstallerPath = "/_assets/Snap.Hutao.Extended.appinstaller";
    private const string PublishPackageName = "Snap.Hutao.Extended";

    // Avoid injecting services directly
    private readonly IServiceProvider serviceProvider;

    [GeneratedConstructor]
    public partial UpdateService(IServiceProvider serviceProvider);

    public string? UpdateInfo { get; set; }

    public async ValueTask<CheckUpdateResult> CheckUpdateAsync(CancellationToken token = default)
    {
        using SentrySpanScope span = SentrySpanScope.StartOperation("update.check", "update");
        span.SetData("update.current_version", $"{HutaoRuntime.Version}");

        using (IServiceScope scope = serviceProvider.CreateScope())
        {
            CheckUpdateResult checkUpdateResult = new();
            try
            {
                ITaskContext taskContext = scope.ServiceProvider.GetRequiredService<ITaskContext>();
                await taskContext.SwitchToBackgroundAsync();

                if (RuntimeEnvironment.IsPackaged)
                {
                    Uri? descriptorUri = GetPackagedAppInstallerUri();
                    if (descriptorUri is null)
                    {
                        checkUpdateResult.Kind = CheckUpdateResultKind.AppInstallerUnavailable;
                        return checkUpdateResult;
                    }

                    Version? remoteVersion = null;
                    try
                    {
                        remoteVersion = await GetRemoteAppInstallerVersionAsync(descriptorUri, token).ConfigureAwait(false);
                    }
                    catch (Exception ex) when (ex is HttpRequestException or IOException or System.Xml.XmlException
                        || (ex is OperationCanceledException && !token.IsCancellationRequested))
                    {
                        SentrySdk.CaptureException(ex);
                    }

                    if (remoteVersion is not null)
                    {
                        checkUpdateResult.PackageInformation = new HutaoPackageInformation { Version = remoteVersion };
                        checkUpdateResult.Kind = !LocalSetting.Get(SettingKeys.OverrideUpdateVersionComparison, false)
                            && HutaoRuntime.Version >= remoteVersion
                            ? CheckUpdateResultKind.AlreadyUpdated
                            : CheckUpdateResultKind.UpdateAvailable;
                        return checkUpdateResult;
                    }

                    // Only public packages can fall back to the public release metadata and Mirror Chyan.
                    if (!IsPublishPackage())
                    {
                        checkUpdateResult.Kind = CheckUpdateResultKind.VersionApiInvalidResponse;
                        return checkUpdateResult;
                    }
                }

                HutaoInfrastructureClient infrastructureClient = scope.ServiceProvider.GetRequiredService<HutaoInfrastructureClient>();
                HutaoResponse<HutaoPackageInformation> response = await infrastructureClient.GetHutaoVersionInformationAsync(token).ConfigureAwait(false);

                if (!ResponseValidator.TryValidate(response, scope.ServiceProvider, out HutaoPackageInformation? packageInformation))
                {
                    checkUpdateResult.Kind = CheckUpdateResultKind.VersionApiInvalidResponse;
                    return checkUpdateResult;
                }

                checkUpdateResult.Kind = CheckUpdateResultKind.UpdateAvailable;
                checkUpdateResult.PackageInformation = packageInformation;

                if (!LocalSetting.Get(SettingKeys.OverrideUpdateVersionComparison, false))
                {
                    // Launched in an updated version
                    if (HutaoRuntime.Version >= checkUpdateResult.PackageInformation.Version)
                    {
                        checkUpdateResult.Kind = CheckUpdateResultKind.AlreadyUpdated;
                        return checkUpdateResult;
                    }
                }

                return checkUpdateResult;
            }
            finally
            {
                span.SetData("update.result", checkUpdateResult.Kind.ToString());
                UpdateInfo = checkUpdateResult.Kind switch
                {
                    CheckUpdateResultKind.UpdateAvailable => SH.FormatViewModelSettingUpdateAvailable(checkUpdateResult.PackageInformation?.Version.ToString()),
                    CheckUpdateResultKind.AlreadyUpdated => SH.ViewModelSettingAlreadyUpdated,
                    CheckUpdateResultKind.VersionApiInvalidResponse or CheckUpdateResultKind.VersionApiInvalidSha256 => SH.ViewModelSettingCheckUpdateFailed,
                    CheckUpdateResultKind.AppInstallerUnavailable => SH.ServiceUpdateAppInstallerUnavailable,
                    _ => default,
                };
            }
        }
    }

    public async ValueTask TriggerUpdateAsync(CheckUpdateResult result, bool isAutomatic = false, CancellationToken token = default)
    {
        if (result.Kind is CheckUpdateResultKind.AppInstallerUnavailable)
        {
            using IServiceScope unavailableScope = serviceProvider.CreateScope();
            unavailableScope.ServiceProvider.GetRequiredService<IMessenger>()
                .Send(InfoBarMessage.Error(SH.ServiceUpdateAppInstallerUnavailable));
            return;
        }

        if (result.Kind is not CheckUpdateResultKind.UpdateAvailable)
        {
            return;
        }

        using (IServiceScope scope = serviceProvider.CreateScope())
        {
            ICurrentXamlWindowReference currentXamlWindowReference = scope.ServiceProvider.GetRequiredService<ICurrentXamlWindowReference>();
            IContentDialogFactory contentDialogFactory = scope.ServiceProvider.GetRequiredService<IContentDialogFactory>();
            IMessenger messenger = scope.ServiceProvider.GetRequiredService<IMessenger>();
            MsixUpdateProgress updateProgress = scope.ServiceProvider.GetRequiredService<MsixUpdateProgress>();

            await contentDialogFactory.TaskContext.SwitchToMainThreadAsync();
            if (currentXamlWindowReference.Window is null)
            {
                return;
            }

            try
            {
                if (updateProgress.IsUpdating)
                {
                    return;
                }

                // The user already skipped this version once, don't prompt again on automatic checks.
                // A manual check from the setting page always shows the dialog, so the user can
                // still choose to update.
                if (isAutomatic && IsVersionSkipped(result.PackageInformation?.Version))
                {
                    return;
                }

                ContentDialogResult installUpdateUserConsentResult = await contentDialogFactory
                    .CreateForConfirmCancelWithSecondaryAsync(
                        SH.FormatViewTitleUpdatePackageAvailableTitle(result.PackageInformation?.Version),
                        RuntimeEnvironment.IsUnpackaged ? SH.ServiceUpdateRecommendPackaged : SH.ViewTitileUpdatePackageAvailableContent,
                        SH.ViewTitleUpdatePackageSkipVersionButtonText)
                    .ConfigureAwait(false);

                if (installUpdateUserConsentResult is ContentDialogResult.Secondary)
                {
                    SkipVersion(result.PackageInformation?.Version, messenger);
                    return;
                }

                if (installUpdateUserConsentResult is not ContentDialogResult.Primary)
                {
                    return;
                }

                bool isUnpackaged = RuntimeEnvironment.IsUnpackaged;
                Uri? descriptorUri = isUnpackaged ? null : GetPackagedAppInstallerUri();
                if (!isUnpackaged && descriptorUri is null)
                {
                    messenger.Send(InfoBarMessage.Warning(SH.ServiceUpdateAppInstallerUnavailable));
                    return;
                }

                await InstallFromFeedAsync(descriptorUri ?? GetAppInstallerUri(), updateProgress).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                // Access to the path '?' is denied.
                // 0x80070002 无法启动服务，原因可能是已被禁用或与其相关联的设备没有启动
                // The process cannot access the file '?' because it is being used by another process.
                // 0x80070005 Attempted to perform an unauthorized operation.
                messenger.Send(InfoBarMessage.Error(ex));
            }
        }
    }

    private static bool IsVersionSkipped(Version? version)
    {
        return version is not null && LocalSetting.Get(SettingKeys.SkippedUpdateVersion, string.Empty) == version.ToString();
    }

    private static void SkipVersion(Version? version, IMessenger messenger)
    {
        if (version is null)
        {
            return;
        }

        LocalSetting.Set(SettingKeys.SkippedUpdateVersion, version.ToString());
        messenger.Send(InfoBarMessage.Success(SH.FormatViewTitleUpdatePackageSkipVersionInfoBarMessage(version)));
    }

    private static async ValueTask<Version?> GetRemoteAppInstallerVersionAsync(Uri uri, CancellationToken token)
    {
        using HttpClient client = new();
        using HttpResponseMessage response = await client.GetAsync(uri, token).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
        using Stream stream = await response.Content.ReadAsStreamAsync(token).ConfigureAwait(false);
        XDocument descriptor = await XDocument.LoadAsync(stream, LoadOptions.None, token).ConfigureAwait(false);
        XElement? root = descriptor.Root;
        // Duplicate MainPackage elements are also a malformed remote descriptor.
        XElement[] mainPackages = root?.Elements().Where(element => element.Name.LocalName == "MainPackage").Take(2).ToArray() ?? [];
        XElement? main = mainPackages.Length == 1 ? mainPackages[0] : null;
        if (root is null
            || root.Name.LocalName != "AppInstaller"
            || (string?)root.Attribute("Uri") != uri.AbsoluteUri
            || (string?)main?.Attribute("Name") != Package.Current.Id.Name
            || (string?)main?.Attribute("Publisher") != Package.Current.Id.Publisher)
        {
            return null;
        }

        string? value = (string?)main?.Attribute("Version");
        return Version.TryParse(value, out Version? remoteVersion) ? remoteVersion : null;
    }

    private static bool IsPublishPackage() => string.Equals(Package.Current.Id.Name, PublishPackageName, StringComparison.Ordinal);

    private static Uri GetAppInstallerUri() => new($"{ServerDomainService.Origin}{AppInstallerPath}");

    private static Uri? GetPackagedAppInstallerUri() => IsPublishPackage() ? GetAppInstallerUri() : null;

    private static ValueTask InstallFromFeedAsync(Uri descriptorUri, MsixUpdateProgress updateProgress)
    {
        // Use the Windows deployment API with the hosted XML. This does not require
        // a local descriptor or the browser's ms-appinstaller protocol handler.
        return updateProgress.RunAsync(progress =>
        {
            PackageManager packageManager = new();
            return packageManager.RequestAddPackageByAppInstallerFileAsync(
                descriptorUri,
                AddPackageByAppInstallerOptions.ForceTargetAppShutdown,
                RequireSystemPackageVolume(packageManager)).AsTask(progress);
        });
    }

    private static PackageVolume RequireSystemPackageVolume(PackageManager packageManager)
    {
        // The restriction applies to the MSIX being deployed, regardless of
        // whether deployment starts from a packaged or unpackaged process.
        // https://github.com/SnapHutaoRemasteringProject/Snap.Hutao.Remastered/issues/24
        PackageVolume systemVolume = packageManager.FindPackageVolumes().FirstOrDefault(static volume => volume.IsSystemVolume && !volume.IsOffline)
            ?? throw new InvalidOperationException(SH.ServiceUpdateSystemPackageVolumeUnavailable);

        // An in-place update cannot move an existing package between volumes.
        if (RuntimeEnvironment.IsPackaged
            && !string.Equals(
                Path.GetPathRoot(Package.Current.InstalledLocation.Path),
                Path.GetPathRoot(systemVolume.PackageStorePath),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(SH.ServiceUpdateMovePackageToSystemVolume);
        }

        return systemVolume;
    }
}
