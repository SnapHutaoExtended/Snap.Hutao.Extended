// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DependencyInjection.Annotation.HttpClient;
using Snap.Hutao.Extended.Web.Endpoint.Hutao;
using System.Net;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace Snap.Hutao.Extended.Web.Hutao.Injection;

[HttpClient(HttpClientConfiguration.Default)]
public sealed partial class HutaoInjectionClient
{
    private const int StatusTimeoutSeconds = 10;

    private readonly IHutaoEndpointsFactory hutaoEndpointsFactory;
    private readonly HttpClient httpClient;

    [GeneratedConstructor]
    public partial HutaoInjectionClient(IServiceProvider serviceProvider, HttpClient httpClient);

    public async ValueTask<InjectionStatusResponse> GetStatusAsync(string accessToken, string gameVersion, int protocolVersion, CancellationToken token)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(StatusTimeoutSeconds));
        string root = ((IHomaRootAccess)hutaoEndpointsFactory.Create()).Root.TrimEnd('/');
        Uri uri = new($"{root}/Injection/Status?gameVersion={Uri.EscapeDataString(gameVersion)}&protocolVersion={protocolVersion}");
        using HttpRequestMessage request = new(HttpMethod.Get, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Accept.ParseAdd("application/json");
        using HttpResponseMessage response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
        string json = await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            throw new InjectionClientException("ServerRejected", $"Injection status request failed with HTTP {(int)response.StatusCode}.");
        }

        InjectionStatusResponse? result = JsonSerializer.Deserialize(json, InjectionJsonContext.Default.InjectionStatusResponse);
        return result ?? throw new InjectionClientException("InvalidResponse", "The injection status response is empty or malformed.");
    }

    public async ValueTask DownloadBundleAsync(string accessToken, string gameVersion, int protocolVersion, string destinationPath, CancellationToken token)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromMinutes(2));
        string root = ((IHomaRootAccess)hutaoEndpointsFactory.Create()).Root.TrimEnd('/');
        Uri uri = new($"{root}/Injection/Artifact/{Uri.EscapeDataString(gameVersion)}?protocolVersion={protocolVersion}");
        using HttpRequestMessage request = new(HttpMethod.Get, uri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using HttpResponseMessage response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, timeout.Token).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode)
        {
            string reason = response.StatusCode == HttpStatusCode.Forbidden ? "DownloadForbidden" : "ServerRejected";
            throw new InjectionClientException(reason, $"Injection artifact request failed with HTTP {(int)response.StatusCode}.");
        }

        await using Stream remote = await response.Content.ReadAsStreamAsync(timeout.Token).ConfigureAwait(false);
        await using FileStream output = new(destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 64 * 1024, FileOptions.Asynchronous);
        await remote.CopyToAsync(output, timeout.Token).ConfigureAwait(false);
        await output.FlushAsync(timeout.Token).ConfigureAwait(false);
    }
}
