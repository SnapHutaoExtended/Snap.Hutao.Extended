// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Control.Theme;
using Snap.Hutao.Extended.ViewModel.Abstraction;
using Snap.Hutao.Extended.ViewModel.Sign;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Card;

public sealed partial class SignInCard : MaterialCardButton
{
    public SignInCard(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        this.InitializeViewModelSlim<SignInViewModel>(serviceProvider);
        this.DataContext<SignInViewModel>()?.AttachXamlElement(AwardScrollViewer);
    }

    public new SignInViewModel DataContext { get => Unsafe.As<SignInViewModel>(base.DataContext); set => base.DataContext = value; }
}
