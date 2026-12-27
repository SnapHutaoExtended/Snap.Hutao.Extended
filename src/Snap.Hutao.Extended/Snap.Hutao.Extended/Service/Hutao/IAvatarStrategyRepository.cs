// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Service.Abstraction;

namespace Snap.Hutao.Extended.Service.Hutao;

public interface IAvatarStrategyRepository : IRepository<AvatarStrategy>
{
    AvatarStrategy? GetStrategyByAvatarId(AvatarId avatarId);

    void AddStrategy(AvatarStrategy strategy);

    void RemoveStrategy(AvatarStrategy strategy);
}