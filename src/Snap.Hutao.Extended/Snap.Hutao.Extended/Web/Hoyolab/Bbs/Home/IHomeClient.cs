// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Response;

namespace Snap.Hutao.Extended.Web.Hoyolab.Bbs.Home;

public interface IHomeClient
{
    ValueTask<Response<NewHomeNewInfo>> GetNewHomeInfoAsync(int gid, CancellationToken token = default);
}