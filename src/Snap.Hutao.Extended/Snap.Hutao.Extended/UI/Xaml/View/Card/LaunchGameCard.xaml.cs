// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Control.Theme;
using Snap.Hutao.Extended.ViewModel.Abstraction;
using Snap.Hutao.Extended.ViewModel.Game;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Card;

public sealed partial class LaunchGameCard : MaterialCardButton
{
    public LaunchGameCard(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        this.InitializeViewModelSlim<ViewModel.Game.LaunchGameViewModelSlim>(serviceProvider);
    }

    public new LaunchGameViewModelSlim DataContext { get => Unsafe.As<LaunchGameViewModelSlim>(base.DataContext); set => base.DataContext = value; }
}
