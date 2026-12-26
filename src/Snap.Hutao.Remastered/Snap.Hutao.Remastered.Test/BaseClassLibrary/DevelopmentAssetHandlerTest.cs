// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Net;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Snap.Hutao.Remastered.Test.BaseClassLibrary;

[TestClass]
public sealed class DevelopmentAssetHandlerTest
{
    private const string Origin = "http://192.168.1.10:15118";
    private const string Canonical = "https://static-hutao.dakang233.com";

    [TestMethod]
    public async Task OnlyAnonymousPublicDownloadsReachTheMirror()
    {
        using HttpClient client = Client(Origin, message =>
        {
            Assert.AreEqual("192.168.1.10", message.RequestUri!.Host);
            Assert.AreEqual(15118, message.RequestUri.Port);
            Assert.AreEqual(string.Empty, message.RequestUri.Query);
            Assert.AreEqual("bytes=7-", message.Headers.Range?.ToString());
            Assert.AreEqual("\"stable\"", message.Headers.IfRange?.ToString());
            Assert.AreEqual("identity", message.Headers.AcceptEncoding.ToString());
            foreach (string name in new[] { "Authorization", "Cookie", "x-hutao-device-id", "User-Agent", "traceparent" })
            {
                Assert.IsFalse(message.Headers.Contains(name));
            }

            return new HttpResponseMessage(HttpStatusCode.PartialContent);
        });

        foreach (string path in new[] { "/static/raw/item.png", "/static/size", "/static/zip/a.zip", "/static/metadata/test.hutaobin", "/_assets/test.msix", "/patch/hutao.json", "/patch/installer.json", "/git-repository/all.json" })
        {
            using HttpRequestMessage request = new(HttpMethod.Get, Canonical + path + "?test=omitted");
            request.Headers.Range = new RangeHeaderValue(7, null);
            request.Headers.IfRange = new RangeConditionHeaderValue(new EntityTagHeaderValue("\"stable\""));
            foreach (string name in new[] { "Authorization", "Cookie", "x-hutao-device-id", "User-Agent", "traceparent" })
            {
                request.Headers.TryAddWithoutValidation(name, "test");
            }

            using HttpResponseMessage response = await client.SendAsync(request);
            Assert.AreEqual(HttpStatusCode.PartialContent, response.StatusCode);
            Assert.AreSame(request, response.RequestMessage);
            Assert.AreEqual(Canonical + path + "?test=omitted", request.RequestUri!.AbsoluteUri);
        }
    }

    [TestMethod]
    public async Task ApiCallsAndUnsafeRequestsKeepTheirNormalTransport()
    {
        using HttpClient client = Client(Origin, _ => throw new InvalidOperationException());
        foreach (string url in new[]
        {
            "https://hutao.dakang233.com/account", "https://other.example/static/size",
            Canonical + ".example/static/size", Canonical + "/account", Canonical + ":444/static/size",
            Canonical + "/patch/account", "http://static-hutao.dakang233.com/static/raw/a.png",
        })
        {
            using HttpResponseMessage response = await client.GetAsync(url);
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        using HttpResponseMessage post = await client.PostAsync(Canonical + "/static/size", null);
        Assert.AreEqual(HttpStatusCode.OK, post.StatusCode);
        using HttpClient disabled = Client(null, _ => throw new InvalidOperationException());
        using HttpResponseMessage normal = await disabled.GetAsync(Canonical + "/static/size");
        Assert.AreEqual(HttpStatusCode.OK, normal.StatusCode);
    }

    [TestMethod]
    public async Task NoPublicFallbackOrRedirect()
    {
        using HttpClient client = Client("http://127.0.0.1:15118/", message =>
            new HttpResponseMessage(message.Method == HttpMethod.Head ? HttpStatusCode.NotFound : HttpStatusCode.Redirect));
        using HttpRequestMessage head = new(HttpMethod.Head, Canonical + "/static/size");
        using HttpResponseMessage response = await client.SendAsync(head);
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        await Assert.ThrowsExactlyAsync<HttpRequestException>(() => client.GetAsync(Canonical + "/static/size"));
    }

    [TestMethod]
    public void RejectNonLocalHostsAndNonOriginValues()
    {
        foreach (string address in new[] { "http://1.1.1.1", "file:///C:/", "http://example.test", Origin + "/other", Origin + "?query", "http://test@10.0.0.1", "http://172.32.0.1", "http://169.254.169.254", "http://10.0.0.1:0" })
        {
            Assert.ThrowsExactly<ArgumentException>(() => new DevelopmentAssetHandler(address, null));
        }
    }

    private static HttpClient Client(string? origin, Func<HttpRequestMessage, HttpResponseMessage> send)
    {
        return new HttpClient(new DevelopmentAssetHandler(origin, new Handler(send))
        {
            InnerHandler = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK)),
        });
    }

    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(send(request));
        }
    }
}
