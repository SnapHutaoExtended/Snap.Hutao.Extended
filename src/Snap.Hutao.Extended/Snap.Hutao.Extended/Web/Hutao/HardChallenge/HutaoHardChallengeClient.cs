// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DependencyInjection.Annotation.HttpClient;
using Snap.Hutao.Extended.Web.Endpoint.Hutao;
using Snap.Hutao.Extended.Web.Hutao.Response;
using Snap.Hutao.Extended.Web.Request.Builder;
using Snap.Hutao.Extended.Web.Request.Builder.Abstraction;
using System.Net.Http;

namespace Snap.Hutao.Extended.Web.Hutao.HardChallenge;

[HttpClient(HttpClientConfiguration.Default)]
public sealed partial class HutaoHardChallengeClient
{
    private readonly IHttpRequestMessageBuilderFactory httpRequestMessageBuilderFactory;
    private readonly IHutaoEndpointsFactory hutaoEndpointsFactory;
    private readonly HttpClient httpClient;

    [GeneratedConstructor]
    public partial HutaoHardChallengeClient(IServiceProvider serviceProvider, HttpClient httpClient);

    public async ValueTask<HutaoResponse<ChallengeStatistics>> GetStatisticsAsync(bool last, CancellationToken token)
    {
        HttpRequestMessageBuilder builder = httpRequestMessageBuilderFactory.Create()
            .SetRequestUri(hutaoEndpointsFactory.Create().HardChallengeStatistics(last))
            .Get();
        HutaoResponse<ChallengeStatistics>? response = await builder
            .SendAsync<HutaoResponse<ChallengeStatistics>>(httpClient, token).ConfigureAwait(false);
        return Web.Response.Response.DefaultIfNull(response);
    }

    public async ValueTask<HutaoResponse> UploadAsync(ChallengeSubmission submission, CancellationToken token)
    {
        HttpRequestMessageBuilder builder = httpRequestMessageBuilderFactory.Create()
            .SetRequestUri(hutaoEndpointsFactory.Create().HardChallengeUpload())
            .PostJson(submission);
        HutaoResponse? response = await builder.SendAsync<HutaoResponse>(httpClient, token).ConfigureAwait(false);
        return Web.Response.Response.DefaultIfNull(response);
    }
}
