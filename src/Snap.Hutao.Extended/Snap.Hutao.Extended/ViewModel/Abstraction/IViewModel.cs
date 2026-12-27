// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Abstraction;
using Snap.Hutao.Extended.UI.Xaml;

namespace Snap.Hutao.Extended.ViewModel.Abstraction;

public interface IViewModel : IPageScoped, IResurrectable, IViewUnloadAware
{
    CancellationToken CancellationToken { get; set; }

    SemaphoreSlim CriticalSection { get; }

    IDeferContentLoader? DeferContentLoader { get; set; }

    void Uninitialize();
}