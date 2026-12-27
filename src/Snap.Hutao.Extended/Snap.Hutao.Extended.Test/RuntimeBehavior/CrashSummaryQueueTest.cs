// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Logging;
using System.IO;
using System.Net;
using System.Net.Http;

namespace Snap.Hutao.Extended.Test.RuntimeBehavior;

[TestClass]
public sealed class CrashSummaryQueueTest
{
    private readonly string path = Path.GetTempFileName();
    private readonly Version version = new(2, 1, 10, 0);

    [TestCleanup]
    public void Cleanup()
    {
        File.Delete(path);
    }

    [TestMethod]
    public async Task DefaultOffAndOptOutDoNotSendAcrossLaunches()
    {
        Capture handler = new();
        using HttpClient client = new(handler);
        CrashSummaryQueue queue = new(path);
        queue.Record(new IOException("private"), version, 11);
        Assert.AreEqual(0L, new FileInfo(path).Length);
        queue.Enabled = true;
        queue.Record(new Exception("private"), version, 11);
        queue.Enabled = false;
        CrashSummaryQueue restarted = new(path) { Enabled = true };
        await restarted.FlushAsync(client);
        Assert.AreEqual(0, handler.Bodies.Count);
    }

    [TestMethod]
    public async Task OnlyLastCategoryAndVersionsSurviveAndFailureIsNotRetried()
    {
        Capture handler = new();
        using HttpClient client = new(handler);
        CrashSummaryQueue queue = new(path) { Enabled = true };
        queue.Record(new Exception("device-id"), version, 11);
        queue.Record(new IOException(@"C:\local\private.db user@example.invalid", new Exception("session")), version, 10);
        Assert.AreEqual("2.1.10|10|3", File.ReadAllText(path));
        CrashSummaryQueue restarted = new(path) { Enabled = true };
        await restarted.FlushAsync(client);
        await restarted.FlushAsync(client);
        Assert.AreEqual("https://hutao.dakang233.com/HutaoLog/Summary", handler.Target);
        Assert.IsFalse(handler.HasHeaders);
        CollectionAssert.AreEqual(new[] { """{"consent":true,"version":"2.1.10","windows":10,"category":3}""" }, handler.Bodies);
        Assert.AreEqual(0L, new FileInfo(path).Length);
    }

    [TestMethod]
    public async Task CorruptOrExpiredFileIsNeverSent()
    {
        Capture handler = new();
        using HttpClient client = new(handler);
        CrashSummaryQueue queue = new(path) { Enabled = true };
        foreach (string input in new[] { "2.1.10|11|88", "invalid", "2.1.10|12|1", "3.1.10|11|1", "2.1.10|11|5|extra", new string('x', 512) })
        {
            File.WriteAllText(path, input);
            await queue.FlushAsync(client);
        }

        queue.Record(new Exception(), version, 11);
        File.SetLastWriteTimeUtc(path, DateTime.UtcNow.AddDays(-8));
        await queue.FlushAsync(client);
        Assert.AreEqual(0, handler.Bodies.Count);
    }

    [TestMethod]
    public async Task TurningOffCancelsActiveRequest()
    {
        Capture handler = new() { Wait = true };
        using HttpClient client = new(handler);
        CrashSummaryQueue queue = new(path) { Enabled = true };
        queue.Record(new Exception(), version, 11);
        Task sending = queue.FlushAsync(client);
        await handler.Started.Task.WaitAsync(TimeSpan.FromSeconds(2));
        queue.Enabled = false;
        await sending.WaitAsync(TimeSpan.FromSeconds(2));
        Assert.IsTrue(handler.Canceled);
    }

    private sealed class Capture : HttpMessageHandler
    {
        public bool Wait { get; init; }
        public bool Canceled { get; private set; }
        public TaskCompletionSource Started { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public string? Target { get; private set; }
        public bool HasHeaders { get; private set; }
        public List<string> Bodies { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HasHeaders = request.Headers.Any();
            Target = request.RequestUri?.AbsoluteUri;
            Bodies.Add(await request.Content!.ReadAsStringAsync(cancellationToken));
            Started.SetResult();
            if (Wait)
            {
                try
                {
                    await Task.Delay(Timeout.Infinite, cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    Canceled = true;
                    throw;
                }
            }

            return new(HttpStatusCode.ServiceUnavailable);
        }
    }
}
