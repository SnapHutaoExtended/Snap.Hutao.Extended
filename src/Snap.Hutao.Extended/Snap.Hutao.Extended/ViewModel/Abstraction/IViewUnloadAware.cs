// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Property;

namespace Snap.Hutao.Extended.ViewModel.Abstraction;

public interface IViewUnloadAware
{
    IProperty<bool> IsViewUnloaded { get; }
}