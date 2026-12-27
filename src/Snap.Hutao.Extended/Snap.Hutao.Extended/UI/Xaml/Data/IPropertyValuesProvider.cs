// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.UI.Xaml.Data;

public interface IPropertyValuesProvider
{
    object? GetPropertyValue(string name);
}