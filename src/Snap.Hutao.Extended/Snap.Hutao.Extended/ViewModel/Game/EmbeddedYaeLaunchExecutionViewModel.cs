// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Property;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Game;
using Snap.Hutao.Extended.Service.Game.Package;
using Snap.Hutao.Extended.Service.Game.Scheme;
using Snap.Hutao.Extended.Service.Notification;
using Snap.Hutao.Extended.UI.Xaml.View.Dialog;

namespace Snap.Hutao.Extended.ViewModel.Game;

[Service(ServiceLifetime.Transient)]
public sealed partial class EmbeddedYaeLaunchExecutionViewModel : IViewModelSupportLaunchExecution
{
    private readonly IServiceProvider serviceProvider;
    private readonly LaunchOptions launchOptions;
    private readonly IGameService gameService;
    private readonly ITaskContext taskContext;
    private readonly LaunchGameShared shared;
    private readonly IMessenger messenger;

    [GeneratedConstructor]
    public partial EmbeddedYaeLaunchExecutionViewModel(IServiceProvider serviceProvider);

    public LaunchSchemeFilteredGameAccountsView CurrentSchemeFilteredGameAccountsView { get => field ??= new(Property.Create(false), gameService, taskContext, messenger); }

    LaunchScheme? IViewModelSupportLaunchExecution.TargetScheme { get => CurrentSchemeFilteredGameAccountsView.Scheme; }

    LaunchScheme? IViewModelSupportLaunchExecution.CurrentScheme { get => CurrentSchemeFilteredGameAccountsView.Scheme; }

    GameAccount? IViewModelSupportLaunchExecution.GameAccount { get => CurrentSchemeFilteredGameAccountsView.View?.CurrentItem; }

    ValueTask<BlockDeferral<PackageConvertStatus>> IViewModelSupportLaunchExecution.CreateConvertBlockDeferralAsync()
    {
        return BlockDeferral<PackageConvertStatus>.CreateAsync<LaunchGamePackageConvertDialog>(serviceProvider, static (state, dialog) => dialog.State = state);
    }

    public async ValueTask<bool> InitializeAsync()
    {
        try
        {
            LaunchScheme? currentScheme = launchOptions.GamePathEntry.Value is not null
                ? shared.GetCurrentLaunchSchemeFromConfigurationFile()
                : default;

            await taskContext.SwitchToMainThreadAsync();
            await CurrentSchemeFilteredGameAccountsView.SetAsync(currentScheme).ConfigureAwait(true);
            return true;
        }
        catch (Exception ex)
        {
            messenger.Send(InfoBarMessage.Error(ex));
            return false;
        }
    }
}