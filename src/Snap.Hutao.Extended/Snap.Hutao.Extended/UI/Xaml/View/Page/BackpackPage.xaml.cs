// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Snap.Hutao.Extended.UI.Xaml.Behavior.Action;
using Snap.Hutao.Extended.UI.Xaml.Control;
using Snap.Hutao.Extended.ViewModel.Backpack;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Page;

public sealed partial class BackpackPage : ScopedPage
{
    public BackpackPage()
    {
        InitializeComponent();
    }

    protected override void LoadingOverride()
    {
        InitializeDataContext<BackpackViewModel>();
    }

    [WinRT.DynamicWindowsRuntimeCast(typeof(global::Microsoft.UI.Xaml.FrameworkElement))]
    private void OnPurchasedAppendPropIconTapped(object sender, TappedRoutedEventArgs e)
    {
        // The whole card opens the item detail flyout on Tapped, stop it from replacing this one.
        e.Handled = true;

        if (sender is FrameworkElement element)
        {
            ShowAttachedFlyoutAction.ShowAttachedFlyout(element);
        }
    }

    public new BackpackViewModel DataContext { get => Unsafe.As<BackpackViewModel>(base.DataContext); set => base.DataContext = value; }
}
