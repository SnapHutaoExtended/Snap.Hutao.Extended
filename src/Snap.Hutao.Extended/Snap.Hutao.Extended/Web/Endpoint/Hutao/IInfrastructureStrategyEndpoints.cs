// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Web.Endpoint.Hutao;

public interface IInfrastructureStrategyEndpoints : IInfrastructureRootAccess
{
    string StrategyAll()
    {
        return $"{Root}/strategy/all";
    }

    public string StrategyItem(AvatarId avatarId)
    {
        return $"{Root}/strategy/item?item_id={avatarId}";
    }
}