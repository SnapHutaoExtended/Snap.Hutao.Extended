// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Control.Theme;
using Snap.Hutao.Extended.ViewModel.Abstraction;
using Snap.Hutao.Extended.ViewModel.GachaLog;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Card;

public sealed partial class GachaStatisticsCard : MaterialCardButton
{
    public GachaStatisticsCard(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        this.InitializeViewModelSlim<ViewModel.GachaLog.GachaLogViewModelSlim>(serviceProvider);
    }

    public new GachaLogViewModelSlim DataContext { get => Unsafe.As<GachaLogViewModelSlim>(base.DataContext); set => base.DataContext = value; }
}
