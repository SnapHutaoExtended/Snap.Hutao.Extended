// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Response;

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.Event.Miyolive;

public interface IMiyoliveClient
{
    ValueTask<Response<CodeListWrapper>> RefreshCodeAsync(string actId, CancellationToken token = default);
}