// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Core.DependencyInjection.Abstraction;

public interface IOverseaSupportFactory<out TClient>
{
    TClient Create(bool isOversea);
}