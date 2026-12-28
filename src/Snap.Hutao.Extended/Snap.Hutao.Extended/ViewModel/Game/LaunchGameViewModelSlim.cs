// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.
// Copyright (c) Millennium-Science-Technology-R-D-Inst. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Snap.Hutao.Extended.Core.Diagnostics;
using Snap.Hutao.Extended.Core.Logging;
using Snap.Hutao.Extended.Core.Property;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Game;
using Snap.Hutao.Extended.Service.Game.Package;
using Snap.Hutao.Extended.Service.Game.Scheme;
using Snap.Hutao.Extended.Service.Injection;
using Snap.Hutao.Extended.Service.User;
using Snap.Hutao.Extended.UI.Xaml.View.Dialog;
using Snap.Hutao.Extended.UI.Xaml.View.Page;
using Snap.Hutao.Extended.ViewModel.User;
using Snap.Hutao.Extended.Web.Hoyolab.Takumi.Binding;
using System.Diagnostics;

namespace Snap.Hutao.Extended.ViewModel.Game;

[BindableCustomPropertyProvider]
[Service(ServiceLifetime.Transient)]
public sealed partial class LaunchGameViewModelSlim : Abstraction.ViewModelSlim<LaunchGamePage>,
    IViewModelSupportLaunchExecution,
    IRecipient<UserAndUidChangedMessage>
{
    private readonly IServiceProvider serviceProvider;
    private readonly IGameService gameService;
    private readonly IUserService userService;
    private readonly ITaskContext taskContext;
    private readonly IMessenger messenger;

    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial LaunchGameViewModelSlim(IServiceProvider serviceProvider);

    public partial LaunchGameShared Shared { get; }

    public partial LaunchStatusOptions LaunchStatusOptions { get; }

    public partial LaunchOptions LaunchOptions { get; }

    public InjectionAccessService InjectionAccess => serviceProvider.GetRequiredService<InjectionAccessService>();

    public LaunchSchemeFilteredGameAccountsView CurrentSchemeFilteredGameAccountsView { get => field ??= new(Property.Create(false), gameService, taskContext, messenger); }

    [ObservableProperty]
    public partial bool NeedsGamePath { get; set; }

    [ObservableProperty]
    public partial UserGameRole? CurrentUserGameRole { get; set; }

    LaunchScheme? IViewModelSupportLaunchExecution.TargetScheme { get => CurrentSchemeFilteredGameAccountsView.Scheme; }

    LaunchScheme? IViewModelSupportLaunchExecution.CurrentScheme { get => CurrentSchemeFilteredGameAccountsView.Scheme; }

    GameAccount? IViewModelSupportLaunchExecution.GameAccount { get => CurrentSchemeFilteredGameAccountsView.View?.CurrentItem; }

    ValueTask<BlockDeferral<PackageConvertStatus>> IViewModelSupportLaunchExecution.CreateConvertBlockDeferralAsync()
    {
        // Should never happen: slim does not support package conversion.
        Debugger.Break();
        return BlockDeferral<PackageConvertStatus>.CreateAsync<LaunchGamePackageConvertDialog>(serviceProvider, static (state, dialog) => dialog.State = state);
    }

    public void Receive(UserAndUidChangedMessage message)
    {
        // There is no way to change UsingHoyolabAccount when viewing cards.
        // So we don't need to update CurrentUserGameRole when UsingHoyolabAccount changed.
        if (!LaunchOptions.UsingHoyolabAccount.Value)
        {
            return;
        }

        taskContext.InvokeOnMainThread(() =>
        {
            // We will fetch the UserGameRole when loading.
            if (!IsInitialized)
            {
                return;
            }

            CurrentUserGameRole = message.User?.UserGameRoles.CurrentItem;
        });
    }

    protected override async Task LoadAsync()
    {
        using SentrySpanScope span = SentrySpanScope.StartTransaction($"{nameof(LaunchGameViewModelSlim)}.Load", "ui.load");

        if (Shared.GetCurrentLaunchSchemeFromConfigurationFile() is not { } scheme)
        {
            // The scheme is null, user must go to LaunchGamePage to select a proper game path.
            IsInitialized = false;
            NeedsGamePath = true;
            return;
        }

        NeedsGamePath = false;
        await CurrentSchemeFilteredGameAccountsView.SetAsync(scheme).ConfigureAwait(true);
        await InjectionAccess.RefreshAsync().ConfigureAwait(true);
        Shared.ResumeLaunchExecutionAsync(this).SafeForget();

        UserGameRole? userGameRole = LaunchOptions.UsingHoyolabAccount.Value
            ? await userService.GetCurrentUserGameRoleAsync().ConfigureAwait(false)
            : default;

        await taskContext.SwitchToMainThreadAsync();
        CurrentUserGameRole = userGameRole;
        IsInitialized = true;
    }

    [Command("LaunchCommand")]
    private async Task LaunchAsync()
    {
        SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateUI("Launch game", "LaunchGameViewModelSlim.Command"));

        UserAndUid? userAndUid = await userService.GetCurrentUserAndUidAsync().ConfigureAwait(false);
        if (LaunchOptions.AdvancedStartDelayedOnGameLaunch.Value)
        {
            Shared.LaunchAdvancedDelayedAsync().SafeForget();
        }
        await Shared.DefaultLaunchExecutionAsync(this, userAndUid).ConfigureAwait(false);
    }
}