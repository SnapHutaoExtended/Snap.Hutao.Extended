using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;

namespace Snap.Hutao.Remastered.Test.BaseClassLibrary;

[TestClass]
public sealed class HttpClientTest
{
    [TestMethod]
    public async Task RedirectionHeaderTest()
    {
        // Keep the redirect contract test independent of any public installation.
        using CancellationTokenSource timeout = new(TimeSpan.FromSeconds(10));
        using TcpListener listener = new(IPAddress.Loopback, 0);
        listener.Start();
        using HttpClient client = new(new HttpClientHandler { UseCookies = false, UseProxy = false, AllowAutoRedirect = false });
        Task<HttpResponseMessage> request = client.GetAsync($"http://{listener.LocalEndpoint}/docs/statements/tos.html", timeout.Token);
        using TcpClient server = await listener.AcceptTcpClientAsync(timeout.Token);
        using NetworkStream stream = server.GetStream();
        using StreamReader reader = new(stream, leaveOpen: true);
        while (await reader.ReadLineAsync(timeout.Token) is { Length: > 0 })
        {
        }

        await stream.WriteAsync("HTTP/1.1 302 Found\r\nLocation: /docs/zh/statements/tos.html\r\nContent-Length: 0\r\nConnection: close\r\n\r\n"u8.ToArray(), timeout.Token);
        using HttpResponseMessage response = await request;
        Assert.AreEqual(HttpStatusCode.Found, response.StatusCode);
        Assert.AreEqual("/docs/zh/statements/tos.html", response.Headers.Location?.OriginalString);
    }
}
