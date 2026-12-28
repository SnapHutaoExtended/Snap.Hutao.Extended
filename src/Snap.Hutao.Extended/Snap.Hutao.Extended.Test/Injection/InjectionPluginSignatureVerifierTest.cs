// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.Injection;
using System.IO;

namespace Snap.Hutao.Extended.Test.Injection;

[TestClass]
public sealed class InjectionPluginSignatureVerifierTest
{
    [TestMethod]
    public void PinnedAuthenticodePluginIsAcceptedAndTamperingIsRejected()
    {
        string? signedPath = Environment.GetEnvironmentVariable("HUTAO_SIGNED_INJECTION_PLUGIN");
        if (string.IsNullOrWhiteSpace(signedPath) || !File.Exists(signedPath))
        {
            Assert.Inconclusive("Set HUTAO_SIGNED_INJECTION_PLUGIN to the signed test plugin.");
            return;
        }

        Assert.IsTrue(InjectionPluginSignatureVerifier.Verify(signedPath, out string failure), failure);
        string copy = Path.Combine(Path.GetTempPath(), "hutao-injection-signature-" + Guid.NewGuid().ToString("N") + ".dll");
        try
        {
            File.Copy(signedPath, copy);
            Assert.IsTrue(InjectionPluginSignatureVerifier.Verify(copy, out failure), failure);
            byte[] bytes = File.ReadAllBytes(copy);
            bytes[bytes.Length / 2] ^= 0x5A;
            File.WriteAllBytes(copy, bytes);
            Assert.IsFalse(InjectionPluginSignatureVerifier.Verify(copy, out _));
        }
        finally
        {
            File.Delete(copy);
        }
    }
}
