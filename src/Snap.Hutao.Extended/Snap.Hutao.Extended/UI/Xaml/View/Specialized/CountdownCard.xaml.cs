// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.ViewModel.GachaLog;

namespace Snap.Hutao.Extended.UI.Xaml.View.Specialized;

[DependencyProperty<string>("Title")]
[DependencyProperty<IList<Countdown>>("Countdowns")]
public sealed partial class CountdownCard : UserControl
{
    public CountdownCard()
    {
        InitializeComponent();
    }
}