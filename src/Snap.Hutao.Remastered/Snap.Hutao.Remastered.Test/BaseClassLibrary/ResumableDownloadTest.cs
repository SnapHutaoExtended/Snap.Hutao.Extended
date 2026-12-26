// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Net;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Snap.Hutao.Remastered.Test.BaseClassLibrary;

[TestClass]
public sealed class ResumableDownloadTest
{
    [TestMethod]
    public async Task InterruptedObjectContinuesFromTheFirstMissingByte()
    {
        using MemoryStream output = new();
        long finished = 0;
        using HttpClient client = new(new TestHandler((request, call) =>
        {
            if (call == 1)
            {
                Assert.IsNull(request.Headers.Range);
                return Document("abc", 6);
            }

            Assert.AreEqual(2, call);
            Assert.AreEqual("bytes=3-", request.Headers.Range?.ToString());
            Assert.AreEqual("\"v1\"", request.Headers.IfRange?.ToString());
            return Partial();
        }));

        Assert.IsTrue(await CopyAsync(client, output, (_, position, _) => finished = position));
        Assert.AreEqual("abcdef", Encoding.ASCII.GetString(output.ToArray()));
        Assert.AreEqual(6L, finished);
    }

    [TestMethod]
    public async Task FullReplacementDiscardsTheOldPrefixAndTail()
    {
        using MemoryStream output = new();
        using HttpClient client = new(new TestHandler((_, call) =>
            call == 1 ? Document("incomplete", 29) : Document("new", 3, "\"v2\"")));
        Assert.IsTrue(await CopyAsync(client, output));
        Assert.AreEqual("new", Encoding.ASCII.GetString(output.ToArray()));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("W/\"v1\"")]
    public async Task NoStrongTagMeansAFullRetry(string? tag)
    {
        using MemoryStream output = new();
        using HttpClient client = new(new TestHandler((request, call) =>
        {
            Assert.IsNull(request.Headers.Range);
            return call == 1 ? Document("abc", 6, tag) : Document("proper", 6);
        }));
        Assert.IsTrue(await CopyAsync(client, output));
        Assert.AreEqual("proper", Encoding.ASCII.GetString(output.ToArray()));
    }

    [TestMethod]
    [DataRow("\"v2\"", 3L, 6L)]
    [DataRow("\"v1\"", 2L, 6L)]
    [DataRow("\"v1\"", 3L, 7L)]
    public async Task PartialResponsesMustMatchTheOriginal(string tag, long offset, long total)
    {
        using MemoryStream output = new();
        using HttpClient client = new(new TestHandler((_, call) =>
            call == 1 ? Document("abc", 6) : Partial(tag, offset, total)));
        await Assert.ThrowsExactlyAsync<InvalidDataException>(() => CopyAsync(client, output));
        Assert.AreEqual("abc", Encoding.ASCII.GetString(output.ToArray()));
    }

    [TestMethod]
    public async Task CancellationStopsWithoutRetrying()
    {
        using MemoryStream output = new();
        using CancellationTokenSource cancel = new();
        using HttpClient client = new(new TestHandler((_, call) =>
        {
            Assert.AreEqual(1, call);
            cancel.Cancel();
            return Document("x", 3);
        }));
        await Assert.ThrowsAsync<OperationCanceledException>(() => CopyAsync(client, output, token: cancel.Token));
    }

    [TestMethod]
    public async Task ErrorDocumentIsNeverExtracted()
    {
        using MemoryStream output = new();
        using HttpClient client = new(new TestHandler((_, _) =>
        {
            HttpResponseMessage response = Document("proxy", 5);
            response.Content.Headers.ContentType = new MediaTypeHeaderValue("text/html");
            return response;
        }));
        Assert.IsFalse(await CopyAsync(client, output));
        Assert.AreEqual(0L, output.Length);
    }

    [TestMethod]
    public async Task OnlyTransientHttpErrorsAreRetried()
    {
        using MemoryStream output = new();
        using HttpClient client = new(new TestHandler((_, call) =>
        {
            Assert.IsTrue(call <= 2);
            return new HttpResponseMessage(call == 1 ? HttpStatusCode.ServiceUnavailable : HttpStatusCode.NotFound);
        }));
        HttpRequestException exception = await Assert.ThrowsExactlyAsync<HttpRequestException>(() => CopyAsync(client, output));
        Assert.AreEqual(HttpStatusCode.NotFound, exception.StatusCode);
    }

    private static Task<bool> CopyAsync(HttpClient client, Stream output, Action<long, long, long>? progress = null, CancellationToken token = default)
    {
        return ResumableDownload.CopyAsync(client, () => new HttpRequestMessage(HttpMethod.Get, "https://test.invalid/archive.zip"),
            output, progress, type => type == "application/zip", token);
    }

    private static HttpResponseMessage Document(string data, long size, string? tag = "\"v1\"")
    {
        HttpResponseMessage result = new(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(Encoding.ASCII.GetBytes(data)),
        };
        result.Content.Headers.ContentLength = size;
        result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
        result.Headers.ETag = tag is null ? null : EntityTagHeaderValue.Parse(tag);
        return result;
    }

    private static HttpResponseMessage Partial(string tag = "\"v1\"", long offset = 3, long total = 6)
    {
        HttpResponseMessage result = Document("def", 3, tag);
        result.StatusCode = HttpStatusCode.PartialContent;
        result.Content.Headers.ContentRange = new ContentRangeHeaderValue(offset, total - 1, total);
        return result;
    }

    private sealed class TestHandler(Func<HttpRequestMessage, int, HttpResponseMessage> next) : HttpMessageHandler
    {
        private int count;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(next(request, ++count));
        }
    }
}
