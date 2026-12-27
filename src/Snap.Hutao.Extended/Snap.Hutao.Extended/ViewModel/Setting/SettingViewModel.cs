// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.
// Copyright (c) Millennium-Science-Technology-R-D-Inst. All rights reserved.
// Licensed under the MIT license.
// Copyright (c) Snap Hutao RP. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.Core;
using Snap.Hutao.Extended.Core.Diagnostics;
using Snap.Hutao.Extended.Core.Logging;
using Snap.Hutao.Extended.Core.Setting;
using Snap.Hutao.Extended.Core.Shell;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Factory.Process;
using Snap.Hutao.Extended.Service;
using Snap.Hutao.Extended.Model;
using Snap.Hutao.Extended.Service.Navigation;
using Snap.Hutao.Extended.Service.Notification;
using Snap.Hutao.Extended.Service.Update;
using Snap.Hutao.Extended.UI.Xaml.View.Window;
using Snap.Hutao.Extended.Web;
using Snap.Hutao.Extended.Win32;
using Snap.Hutao.Extended.Win32.Foundation;
using System.Diagnostics;
using Windows.Foundation;

namespace Snap.Hutao.Extended.ViewModel.Setting;

[Service(ServiceLifetime.Scoped)]
[BindableCustomPropertyProvider]
public sealed partial class SettingViewModel : Abstraction.ViewModel, INavigationRecipient
{
    public const string UIGFImportExport = nameof(UIGFImportExport);

    private readonly IContentDialogFactory contentDialogFactory;
    private readonly IServiceProvider serviceProvider;

    private readonly AccountInsightsWindows accountInsightsWindows;

    [Command("OpenAccountInsightsCommand")]
    private Task OpenAccountInsights()
    {
        return accountInsightsWindows.OpenAsync();
    }

    private readonly IShellLinkInterop shellLinkInterop;
    private readonly IUpdateService updateService;
    private readonly ITaskContext taskContext;
    private readonly IMessenger messenger;
    private readonly IToastNotificationService toastNotificationService;

    private readonly WeakReference<ScrollViewer> weakScrollViewer = new(default!);
    private readonly WeakReference<Border> weakGachaLogBorder = new(default!);

    [GeneratedConstructor]
    public partial SettingViewModel(IServiceProvider serviceProvider);

    public partial SettingGeetestViewModel Geetest { get; }

    public partial SettingAppearanceViewModel Appearance { get; }

    public partial SettingStorageViewModel Storage { get; }

    public partial SettingHotKeyViewModel HotKey { get; }

    public partial SettingHomeViewModel Home { get; }

    public partial SettingGameViewModel Game { get; }

    public partial SettingGachaLogViewModel GachaLog { get; }

    public partial SettingWebViewViewModel WebView { get; }

    public partial AppOptions AppOptions { get; }

    public bool IsCrashSummaryEnabled
    {
        get => CrashSummary.Enabled;
        set
        {
            CrashSummary.Enabled = value;
            OnPropertyChanged(nameof(IsCrashSummaryEnabled));
        }
    }

    partial void PostConstruct(IServiceProvider serviceProvider)
    {
        AppOptions.AutoRestartAsAdmin.PropertyChanged += OnStartupOptionChanged;
        AppOptions.IsStartupEnabled.PropertyChanged += OnStartupOptionChanged;
        AppOptions.IsStartupAsAdminEnabled.PropertyChanged += OnStartupOptionChanged;
    }

    private void OnStartupOptionChanged(object? sender, PropertyChangedEventArgs args)
    {
        OnPropertyChanged(nameof(AutoRestartAsAdminEnabled));
        OnPropertyChanged(nameof(IsStartupEnabled));
        OnPropertyChanged(nameof(IsStartupAsAdminEnabled));
        OnPropertyChanged(nameof(IsStartupAsAdminCardEnabled));
    }

    public override void Dispose()
    {
        AppOptions.AutoRestartAsAdmin.PropertyChanged -= OnStartupOptionChanged;
        AppOptions.IsStartupEnabled.PropertyChanged -= OnStartupOptionChanged;
        AppOptions.IsStartupAsAdminEnabled.PropertyChanged -= OnStartupOptionChanged;
        base.Dispose();
    }

    [ObservableProperty]
    public partial string? UpdateInfo { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsStartupSettingsEnabled))]
    [NotifyPropertyChangedFor(nameof(IsStartupAsAdminCardEnabled))]
    public partial bool IsStartupUpdating { get; private set; }

    public bool IsStartupSettingsEnabled => Environment.IsPrivilegedProcess && !IsStartupUpdating;

    public bool AutoRestartAsAdminEnabled
    {
        get => AppOptions?.AutoRestartAsAdmin?.Value ?? false;
        set
        {
            if (AppOptions is null)
            {
                return;
            }

            if (AppOptions.AutoRestartAsAdmin.Value == value || IsStartupUpdating)
            {
                return;
            }

            if (value && !IsStartupAsAdminEnabled)
            {
                if (IsStartupEnabled)
                {
                    UpdateStartupTaskAsync(true, true, value).SafeForget();
                    return;
                }

                IsStartupAsAdminEnabled = true;
            }

            AppOptions.AutoRestartAsAdmin.Value = value;
            OnPropertyChanged(nameof(AutoRestartAsAdminEnabled));
            OnPropertyChanged(nameof(IsStartupAsAdminCardEnabled));
            OnPropertyChanged(nameof(IsStartupAsAdminEnabled));
        }
    }

    public bool IsStartupAsAdminCardEnabled
    {
        get => IsStartupSettingsEnabled && IsStartupEnabled && !AutoRestartAsAdminEnabled;
    }

    public bool IsStartupEnabled
    {
        get => AppOptions?.IsStartupEnabled?.Value ?? false;
        set
        {
            if (AppOptions is null)
            {
                return;
            }

            if (AppOptions.IsStartupEnabled.Value == value || IsStartupUpdating)
            {
                return;
            }

            UpdateStartupTaskAsync(value, IsStartupAsAdminEnabled).SafeForget();
        }
    }

    public bool IsStartupAsAdminEnabled
    {
        get => AppOptions?.IsStartupAsAdminEnabled?.Value ?? false;
        set
        {
            if (AppOptions is null)
            {
                return;
            }

            if (AppOptions.IsStartupAsAdminEnabled.Value == value || IsStartupUpdating)
            {
                return;
            }

            if (IsStartupEnabled)
            {
                UpdateStartupTaskAsync(true, value).SafeForget();
            }
            else
            {
                AppOptions.IsStartupAsAdminEnabled.Value = value;
                OnPropertyChanged(nameof(IsStartupAsAdminEnabled));
            }
        }
    }

    public void AttachXamlElement(ScrollViewer scrollViewer, Border gachaLogBorder)
    {
        weakScrollViewer.SetTarget(scrollViewer);
        weakGachaLogBorder.SetTarget(gachaLogBorder);
    }

    public async ValueTask<bool> ReceiveAsync(INavigationExtraData data, CancellationToken token)
    {
        if (!await Initialization.Task.ConfigureAwait(false))
        {
            return false;
        }

        if (!weakScrollViewer.TryGetTarget(out ScrollViewer? scrollViewer) ||
            !weakGachaLogBorder.TryGetTarget(out Border? gachaLogBorder))
        {
            return false;
        }

        if (data.Data is UIGFImportExport)
        {
            await taskContext.SwitchToMainThreadAsync();
            Point point = gachaLogBorder.TransformToVisual(scrollViewer).TransformPoint(new(0, 0));
            scrollViewer.ChangeView(null, point.Y, null, true);
            return true;
        }

        return false;
    }

    protected override async ValueTask<bool> LoadOverrideAsync(CancellationToken token)
    {
        MakeSubViewModel([Geetest, Appearance, Storage, HotKey, Home, Game, GachaLog, WebView]);

        Storage.CacheFolderView = new(taskContext, HutaoRuntime.LocalCacheDirectory);
        Storage.DataFolderView = new(taskContext, HutaoRuntime.DataDirectory);

        UpdateInfo = updateService.UpdateInfo;

        // Read the actual task, not a value left behind by a failed registration
        // or by an external disable/delete in Task Scheduler.
        await taskContext.SwitchToBackgroundAsync();
        try
        {
            (bool enabled, bool elevated, string? executable) = UnpackagedStartupTask.Query();
            if (RuntimeEnvironment.IsUnpackaged && enabled && Environment.IsPrivilegedProcess
                && !string.Equals(executable, Environment.ProcessPath, StringComparison.OrdinalIgnoreCase))
            {
                UnpackagedStartupTask.Register(elevated, packaged: false);
            }

            await taskContext.SwitchToMainThreadAsync();
            AppOptions.IsStartupEnabled.Value = enabled;
            if (enabled)
            {
                AppOptions.IsStartupAsAdminEnabled.Value = elevated;
            }
        }
        catch (Exception ex)
        {
            await taskContext.SwitchToMainThreadAsync();
            SentrySdk.CaptureException(ex);
            messenger.Send(InfoBarMessage.Error(SH.ViewModelSettingStartupRegistrationFailed, ex));
        }

        if (AutoRestartAsAdminEnabled && !IsStartupAsAdminEnabled)
        {
            IsStartupAsAdminEnabled = true;
        }

        // Sync existing SQLite value to LocalSetting for Bootstrap to read on next startup.
        // Bootstrap runs before DI/SQLite is initialized, so it can only read from LocalSetting.
        LocalSetting.Set(SettingKeys.AutoRestartAsAdmin, AutoRestartAsAdminEnabled);

        return true;
    }

    [Command("CheckUpdateCommand")]
    private async Task CheckUpdateAsync()
    {
        SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateUI("Check update", "SettingViewModel.Command"));

        using SentrySpanScope span = SentrySpanScope.StartCommand(nameof(SettingViewModel));

        await taskContext.SwitchToBackgroundAsync();

        CheckUpdateResult result = await updateService.CheckUpdateAsync().ConfigureAwait(false);
        await taskContext.InvokeOnMainThreadAsync(() => UpdateInfo = result.Kind switch
        {
            CheckUpdateResultKind.UpdateAvailable => SH.FormatViewModelSettingUpdateAvailable(result.PackageInformation?.Version.ToString()),
            CheckUpdateResultKind.AlreadyUpdated => SH.ViewModelSettingAlreadyUpdated,
            CheckUpdateResultKind.VersionApiInvalidResponse or CheckUpdateResultKind.VersionApiInvalidSha256 => SH.ViewModelSettingCheckUpdateFailed,
            CheckUpdateResultKind.AppInstallerUnavailable => SH.ServiceUpdateAppInstallerUnavailable,
            _ => default!,
        }).ConfigureAwait(false);

        await updateService.TriggerUpdateAsync(result).ConfigureAwait(false);
    }

    [Command("RestartAsElevatedCommand")]
    private void RestartAsElevated()
    {
        SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateUI("Restart as elevated", "NotifyIconViewModel.Command"));

        try
        {
            string? path = RuntimeEnvironment.IsUnpackaged
                ? Environment.ProcessPath ?? Process.GetCurrentProcess().MainModule?.FileName
                : $"shell:AppsFolder\\{HutaoRuntime.FamilyName}!App";

            ArgumentNullException.ThrowIfNull(path);
            ProcessFactory.StartUsingShellExecuteRunAs(path);
        }
        catch (Win32Exception ex)
        {
            // 组或资源的状态不是执行请求操作的正确状态
            if (ex.HResult is HRESULT.E_FAIL)
            {
                try
                {
                    toastNotificationService.ShowText(SH.ViewModelNotifyIconRestartAsElevatedErrorHint);
                    return;
                }
                catch
                {
                    // Ignored
                }
            }

            throw;
        }

        // Current process will exit in PrivatePipeServer
    }

    [Command("CreateDesktopShortcutCommand")]
    private void CreateDesktopShortcutForElevatedLaunchAsync()
    {
        SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateUI("Create desktop shortcut for elevated launch", "SettingViewModel.Command"));

        _ = shellLinkInterop.TryCreateDesktopShortcut()
            ? messenger.Send(InfoBarMessage.Success(SH.ViewModelSettingActionComplete))
            : messenger.Send(InfoBarMessage.Warning(SH.ViewModelSettingCreateDesktopShortcutFailed));
    }

    [Command("CreateGameLaunchShortcutCommand")]
    private void CreateGameLaunchShortcut()
    {
        SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateUI("Create game launch shortcut", "SettingViewModel.Command"));

        _ = shellLinkInterop.TryCreateGameLaunchShortcut()
            ? messenger.Send(InfoBarMessage.Success(SH.ViewModelSettingActionComplete))
            : messenger.Send(InfoBarMessage.Warning(SH.ViewModelSettingCreateDesktopShortcutFailed));
    }

    private async ValueTask UpdateStartupTaskAsync(bool isEnabled, bool runElevated, bool? autoRestart = null)
    {
        if (!IsStartupSettingsEnabled)
        {
            OnStartupOptionChanged(this, new PropertyChangedEventArgs(null));
            return;
        }

        IsStartupUpdating = true;
        try
        {
            await taskContext.SwitchToBackgroundAsync();
            if (isEnabled)
            {
                UnpackagedStartupTask.Register(runElevated, RuntimeEnvironment.IsPackaged);
            }
            else
            {
                UnpackagedStartupTask.Delete();
            }

            await taskContext.SwitchToMainThreadAsync();
            // Commit after the OS accepts the change; failed registrations must
            // not leave an enabled SQLite flag or an optimistic checked switch.
            AppOptions.IsStartupAsAdminEnabled.Value = runElevated;
            AppOptions.IsStartupEnabled.Value = isEnabled;
            if (autoRestart is { } restart)
            {
                AppOptions.AutoRestartAsAdmin.Value = restart;
            }
        }
        catch (Exception ex)
        {
            await taskContext.SwitchToMainThreadAsync();
            SentrySdk.CaptureException(ex);
            messenger.Send(InfoBarMessage.Error(SH.ViewModelSettingStartupRegistrationFailed, ex));
        }
        finally
        {
            await taskContext.SwitchToMainThreadAsync();
            IsStartupUpdating = false;
            OnStartupOptionChanged(this, new PropertyChangedEventArgs(null));
        }
    }
}
