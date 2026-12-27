// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.WinUI.Converters;

namespace Snap.Hutao.Extended.UI.Xaml.Data.Converter;

public sealed partial class EmptyObjectToBoolConverter : EmptyObjectToObjectConverter
{
    public EmptyObjectToBoolConverter()
    {
        EmptyValue = false;
        NotEmptyValue = true;
    }
}