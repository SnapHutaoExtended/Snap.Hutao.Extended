// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.Service.GachaLog;

namespace Snap.Hutao.Extended.UI.Xaml.View.Dialog;

[DependencyProperty<GachaLogFetchStatus>("Status")]
public sealed partial class GachaLogRefreshProgressDialog : ContentDialog
{
    public GachaLogRefreshProgressDialog()
    {
        InitializeComponent();
    }

    public void OnReport(GachaLogFetchStatus status)
    {
        Status = status;
    }
}