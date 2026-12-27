// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.ViewModel.Wiki;

namespace Snap.Hutao.Extended.UI.Xaml.View.Specialized;

[DependencyProperty<BaseValueInfo>("BaseValueInfo")]
[DependencyProperty<bool>("IsPromoteVisible", DefaultValue = true, NotNull = true)]
public sealed partial class BaseValueSlider : UserControl
{
    public BaseValueSlider()
    {
        InitializeComponent();
    }
}