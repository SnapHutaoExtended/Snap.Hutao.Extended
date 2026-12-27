// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Service.Hutao;

public interface IAvatarStrategyService
{
    ValueTask<AvatarStrategy?> GetStrategyByAvatarId(AvatarId avatarId);
}