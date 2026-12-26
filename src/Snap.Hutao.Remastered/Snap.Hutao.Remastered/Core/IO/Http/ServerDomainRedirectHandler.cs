// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using System.Net;
using System.Net.Http;

namespace Snap.Hutao.Remastered.Core.IO.Http;

/// <summary>
/// Global redirect handler.
/// Since SocketsHttpHandler.AllowAutoRedirect=false,
/// this handler manually follows 3xx responses with absolute locations.
/// Reuses the original HttpRequestMessage to preserve HttpCompletionOption and other properties.
/// </summary>
[Service(ServiceLifetime.Transient)]
public sealed partial class ServerDomainRedirectHandler : DelegatingHandler
{
    private const int MaxRedirects = 5;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        HttpResponseMessage response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

        int redirectCount = 0;
        while (IsRedirectStatusCode(response.StatusCode) && redirectCount < MaxRedirects)
        {
            Uri? location = response.Headers.Location;
            if (location is null || !location.IsAbsoluteUri)
            {
                return response;
            }

            response.Dispose();

            // 301/302/303 → GET + clear body
            // 307/308 → preserve method + body
            request.RequestUri = location;
            if (response.StatusCode is not HttpStatusCode.RedirectKeepVerb and not HttpStatusCode.PermanentRedirect)
            {
                request.Method = HttpMethod.Get;
                request.Content = null;
            }

            response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
            redirectCount++;
        }

        return response;
    }

    private static bool IsRedirectStatusCode(HttpStatusCode statusCode)
    {
        return (int)statusCode is >= 300 and < 400;
    }
}
