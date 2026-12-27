// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Markup;
using Snap.Hutao.Extended.Core;

namespace Snap.Hutao.Extended.UI.Xaml.Markup;

[MarkupExtensionReturnType(ReturnType = typeof(bool))]
public sealed partial class IsProcessNotElevatedExtension : MarkupExtension
{
    protected override object ProvideValue()
    {
        return !HutaoRuntime.IsProcessElevated;
    }
}