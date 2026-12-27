// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DependencyInjection.Annotation.HttpClient;
using Snap.Hutao.Extended.Core.ExceptionService;
using Snap.Hutao.Extended.Web.Response;
using System.Net.Http;

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.Event.Miyolive;

[HttpClient(HttpClientConfiguration.Default)]
public sealed partial class MiyoliveClientOversea : IMiyoliveClient
{
    [GeneratedConstructor]
    public partial MiyoliveClientOversea(IServiceProvider serviceProvider, HttpClient httpClient);

    public ValueTask<Response<CodeListWrapper>> RefreshCodeAsync(string actId, CancellationToken token = default)
    {
        return ValueTask.FromException<Response<CodeListWrapper>>(HutaoException.NotSupported());
    }
}