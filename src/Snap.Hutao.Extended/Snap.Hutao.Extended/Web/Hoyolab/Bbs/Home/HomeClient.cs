// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DependencyInjection.Annotation.HttpClient;
using Snap.Hutao.Extended.Web.Endpoint.Hoyolab;
using Snap.Hutao.Extended.Web.Request.Builder;
using Snap.Hutao.Extended.Web.Request.Builder.Abstraction;
using Snap.Hutao.Extended.Web.Response;
using System.Net.Http;

namespace Snap.Hutao.Extended.Web.Hoyolab.Bbs.Home;

[HttpClient(HttpClientConfiguration.XRpc2)]
public sealed partial class HomeClient : IHomeClient
{
    private readonly IHttpRequestMessageBuilderFactory httpRequestMessageBuilderFactory;
    [FromKeyed(ApiEndpointsKind.Chinese)]
    private readonly IApiEndpoints apiEndpoints;
    private readonly HttpClient httpClient;

    [GeneratedConstructor]
    public partial HomeClient(IServiceProvider serviceProvider, HttpClient httpClient);

    public async ValueTask<Response<NewHomeNewInfo>> GetNewHomeInfoAsync(int gid, CancellationToken token = default)
    {
        HttpRequestMessageBuilder builder = httpRequestMessageBuilderFactory.Create()
            .SetRequestUri(apiEndpoints.HomeNew(gid))
            .Get();

        Response<NewHomeNewInfo>? resp = await builder
            .SendAsync<Response<NewHomeNewInfo>>(httpClient, token)
            .ConfigureAwait(false);

        return Response.Response.DefaultIfNull(resp);
    }
}