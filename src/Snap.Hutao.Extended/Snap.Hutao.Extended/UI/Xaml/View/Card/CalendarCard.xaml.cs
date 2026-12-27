// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Control.Theme;
using Snap.Hutao.Extended.ViewModel.Abstraction;
using Snap.Hutao.Extended.ViewModel.Calendar;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Card;

public sealed partial class CalendarCard : MaterialCardButton
{
    public CalendarCard(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        this.InitializeViewModelSlim<ViewModel.Calendar.CalendarViewModel>(serviceProvider);
    }

    public new CalendarViewModel DataContext { get => Unsafe.As<CalendarViewModel>(base.DataContext); set => base.DataContext = value; }
}
