// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Control;

namespace Snap.Hutao.Extended.UI.Xaml.Data.Converter.Specialized;

[DependencyProperty<object>("ListValue")]
[DependencyProperty<object>("GridValue")]
public sealed partial class LayoutSwitchModeConverter : DependencyValueConverter<string, object?>
{
    public override object? Convert(string from)
    {
        return from switch
        {
            LayoutSwitch.List => ListValue,
            LayoutSwitch.Grid => GridValue,
            _ => default,
        };
    }
}