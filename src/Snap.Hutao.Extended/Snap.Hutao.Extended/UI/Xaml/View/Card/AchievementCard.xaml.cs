// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Control.Theme;
using Snap.Hutao.Extended.ViewModel.Abstraction;
using Snap.Hutao.Extended.ViewModel.Achievement;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Card;

public sealed partial class AchievementCard : MaterialCardButton
{
    public AchievementCard(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        this.InitializeViewModelSlim<ViewModel.Achievement.AchievementViewModelSlim>(serviceProvider);
    }

    public new AchievementViewModelSlim DataContext { get => Unsafe.As<AchievementViewModelSlim>(base.DataContext); set => base.DataContext = value; }
}
