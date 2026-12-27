// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Core.DependencyInjection.Abstraction;

public interface IDriverMediaTypeAwareFactory<out TService>
{
    TService Create(string path);
}