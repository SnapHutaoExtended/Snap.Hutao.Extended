// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Endpoint.Hoyolab;

public interface IApiEndpointsFactory
{
    IApiEndpoints Create(ApiEndpointsKind kind);
}