// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DependencyInjection.Annotation.HttpClient;
using Snap.Hutao.Extended.Web.Endpoint.Hoyolab;
using Snap.Hutao.Extended.Web.Request.Builder;
using Snap.Hutao.Extended.Web.Request.Builder.Abstraction;
using Snap.Hutao.Extended.Web.Response;
using System.Net.Http;

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.Event.Miyolive;

[HttpClient(HttpClientConfiguration.Default)]
public sealed partial class MiyoliveClient : IMiyoliveClient
{
    private readonly IHttpRequestMessageBuilderFactory httpRequestMessageBuilderFactory;
    [FromKeyed(ApiEndpointsKind.Chinese)]
    private readonly IApiEndpoints apiEndpoints;
    private readonly HttpClient httpClient;

    [GeneratedConstructor]
    public partial MiyoliveClient(IServiceProvider serviceProvider, HttpClient httpClient);

    public async ValueTask<Response<CodeListWrapper>> RefreshCodeAsync(string actId, CancellationToken token = default)
    {
        HttpRequestMessageBuilder builder = httpRequestMessageBuilderFactory.Create()
            .SetRequestUri(apiEndpoints.MiyoliveRefreshCode())
            .SetHeader("x-rpc-act_id", actId)
            .Get();

        Response<CodeListWrapper>? resp = await builder
            .SendAsync<Response<CodeListWrapper>>(httpClient, token)
            .ConfigureAwait(false);

        return Response.Response.DefaultIfNull(resp);
    }
}