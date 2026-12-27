// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.User;

namespace Snap.Hutao.Extended.Core.DependencyInjection.Abstraction;

public static class OverseaSupportFactoryExtension
{
    extension<TClient>(IOverseaSupportFactory<TClient> factory)
    {
        public TClient CreateFor(UserAndUid userAndUid)
        {
            return factory.Create(userAndUid.IsOversea);
        }
    }
}