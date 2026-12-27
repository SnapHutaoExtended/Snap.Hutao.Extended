// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Navigation;
using Snap.Hutao.Extended.Service.Navigation;
using Snap.Hutao.Extended.UI.Xaml.Control;
using Snap.Hutao.Extended.ViewModel.Plugin;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Page;

public sealed partial class PluginSettingPage : ScopedPage
{
    private PluginSettingTarget? target;

    public PluginSettingPage() => InitializeComponent();

    public new PluginSettingViewModel? DataContext
    {
        get => Unsafe.As<PluginSettingViewModel>(base.DataContext);
        set => base.DataContext = value;
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        target = (e.Parameter as INavigationExtraData)?.Data as PluginSettingTarget;
        base.OnNavigatedTo(e);
    }

    protected override void LoadingOverride()
    {
        InitializeDataContext<PluginSettingViewModel>();
        if (DataContext is { } viewModel) viewModel.Target = target;
    }
}
