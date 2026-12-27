// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DependencyInjection.Annotation.HttpClient;
using Snap.Hutao.Extended.Service.Game;
using Snap.Hutao.Extended.Web.Endpoint.Hutao;
using Snap.Hutao.Extended.Web.Request.Builder;
using Snap.Hutao.Extended.Web.Request.Builder.Abstraction;
using Snap.Hutao.Extended.Web.Response;
using System.Net.Http;

namespace Snap.Hutao.Extended.Web.Hutao.Wallpaper;

[HttpClient(HttpClientConfiguration.Default)]
public sealed partial class HutaoWallpaperClient
{
    private readonly IHttpRequestMessageBuilderFactory httpRequestMessageBuilderFactory;
    private readonly IHutaoEndpointsFactory hutaoEndpointsFactory;
    private readonly ILogger<HutaoWallpaperClient> logger;
    private readonly LaunchOptions launchOptions;
    private readonly IHttpClientFactory clients;
    private readonly HttpClient httpClient;

    [GeneratedConstructor]
    public partial HutaoWallpaperClient(IServiceProvider serviceProvider, HttpClient httpClient);

    public ValueTask<Response<Wallpaper>> GetBingWallpaperAsync(CancellationToken token = default)
    {
        return GetProviderAsync(true, false, token);
    }

    public ValueTask<Response<Wallpaper>> GetLauncherWallpaperAsync(CancellationToken token = default)
    {
        bool oversea = string.Equals(System.IO.Path.GetFileName(launchOptions.GamePathEntry.Value?.Path), "GenshinImpact.exe", StringComparison.OrdinalIgnoreCase);
        return GetProviderAsync(false, oversea, token);
    }

    public ValueTask<Response<Wallpaper>> GetTodayWallpaperAsync(CancellationToken token = default)
    {
        return GetWallpaperAsync(hutaoEndpointsFactory.Create().WallpaperToday(), token);
    }

    private async ValueTask<Response<Wallpaper>> GetProviderAsync(bool bing, bool oversea, CancellationToken token)
    {
        using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(token);
        timeout.CancelAfter(TimeSpan.FromSeconds(8));
        try
        {
            // An unnamed public client has no Hutao device, account or authorization headers.
            using HttpClient provider = clients.CreateClient();
            provider.MaxResponseContentBufferSize = 524288;
            string address = bing ? OnlineWallpaperProvider.Bing : oversea ? OnlineWallpaperProvider.LauncherOs : OnlineWallpaperProvider.LauncherCn;
            using HttpRequestMessage request = new(HttpMethod.Get, address);
            request.Headers.UserAgent.ParseAdd(bing ? "HutaoUE/2.1" : OnlineWallpaperProvider.LauncherAgent);
            using HttpResponseMessage message = await provider.SendAsync(request, timeout.Token).ConfigureAwait(false);
            message.EnsureSuccessStatusCode();
            using JsonDocument document = JsonDocument.Parse(await message.Content.ReadAsByteArrayAsync(timeout.Token).ConfigureAwait(false));
            Wallpaper? result;
            if (bing)
            {
                result = OnlineWallpaperProvider.ReadBing(document.RootElement);
            }
            else
            {
                List<Wallpaper> choices = OnlineWallpaperProvider.ReadLauncher(document.RootElement, oversea);
                result = choices.Count > 0 ? choices[Random.Shared.Next(choices.Count)] : null;
            }

            if (result is not null)
            {
                return new(0, "OK", result);
            }
        }
        catch (Exception ex) when (!token.IsCancellationRequested && ex is HttpRequestException or JsonException or OperationCanceledException)
        {
            logger.LogDebug("Wallpaper provider unavailable ({Failure})", ex.GetType().Name);
        }

        token.ThrowIfCancellationRequested();
        string fallback = bing ? hutaoEndpointsFactory.Create().WallpaperBing() : hutaoEndpointsFactory.Create().WallpaperGenshinLauncher() + $"?oversea={oversea}";
        return await GetWallpaperAsync(fallback, token).ConfigureAwait(false);
    }

    private async ValueTask<Response<Wallpaper>> GetWallpaperAsync(string url, CancellationToken token = default)
    {
        HttpRequestMessageBuilder builder = httpRequestMessageBuilderFactory.Create()
            .SetRequestUri(url)
            .Get();

        Response<Wallpaper>? resp = await builder.SendAsync<Response<Wallpaper>>(httpClient, token).ConfigureAwait(false);
        return Web.Response.Response.DefaultIfNull(resp);
    }
}