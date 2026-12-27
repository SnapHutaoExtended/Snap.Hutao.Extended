// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Hoyolab;

namespace Snap.Hutao.Extended.Web.Endpoint.Hutao;

public interface IInfrastructureEnkaEndpoints : IInfrastructureRootAccess
{
    string Enka(PlayerUid uid)
    {
        return $"{Root}/enka/{uid}";
    }

    string EnkaPlayerInfo(PlayerUid uid)
    {
        return $"{Root}/enka/{uid}/info";
    }
}