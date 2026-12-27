// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.UI.Xaml.Control;
using Snap.Hutao.Extended.ViewModel;
using Snap.Hutao.Extended.Web.Hutao.Redeem;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Page;

public sealed partial class TestPage : ScopedPage
{
    public TestPage()
    {
        InitializeComponent();
    }

    protected override void LoadingOverride()
    {
        InitializeDataContext<TestViewModel>();
    }

    public new TestViewModel DataContext { get => Unsafe.As<TestViewModel>(base.DataContext); set => base.DataContext = value; }

    public List<object?>? RedeemCodeTargetServiceTypes { get; } = ItemsSourceHelper.Create(Enum.GetNames<RedeemCodeTargetServiceType>(), false);

    public List<object?>? InfoBarSeverities { get; } = ItemsSourceHelper.Create(Enum.GetNames<InfoBarSeverity>(), false);
}
