// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Snap.Hutao.Extended.Service.Injection;

public static class InjectionPluginSignatureVerifier
{
    private static readonly string[] TrustedSignerSha256 =
    [
        "4AAB085DC0529E3BB359F79DE23F7C01AE29AB6FEE7925C7DECAE686528F87EF",
    ];

    private static readonly Guid GenericVerifyV2 = new("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

    public static bool Verify(string path, out string failureReason)
    {
        failureReason = string.Empty;
        try
        {
            using X509Certificate signer = X509Certificate.CreateFromSignedFile(path);
            string signerHash = signer.GetCertHashString(HashAlgorithmName.SHA256);
            if (!TrustedSignerSha256.Contains(signerHash, StringComparer.OrdinalIgnoreCase))
            {
                failureReason = "PluginSignerNotTrusted";
                return false;
            }

            int result = VerifyAuthenticode(path);
            // The pinned plugin certificate is self-signed for local deployment. Authenticode still checks the PE digest;
            // certificate pinning above supplies trust when Windows reports that the self-signed root is not trusted.
            if (result != 0 && result != unchecked((int)0x800B0109))
            {
                failureReason = $"PluginSignatureInvalid:0x{result:X8}";
                return false;
            }

            return true;
        }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException or FormatException)
        {
            failureReason = "PluginSignatureInvalid";
            return false;
        }
    }

    private static int VerifyAuthenticode(string path)
    {
        IntPtr pathPointer = Marshal.StringToCoTaskMemUni(path);
        IntPtr filePointer = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());
        IntPtr dataPointer = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustData>());
        try
        {
            WinTrustFileInfo fileInfo = new()
            {
                Size = (uint)Marshal.SizeOf<WinTrustFileInfo>(),
                FilePath = pathPointer,
            };
            Marshal.StructureToPtr(fileInfo, filePointer, false);
            WinTrustData data = new()
            {
                Size = (uint)Marshal.SizeOf<WinTrustData>(),
                UiChoice = 2,
                RevocationChecks = 0,
                UnionChoice = 1,
                File = filePointer,
                StateAction = 1,
                ProviderFlags = 0x10 | 0x1000 | 0x2000,
            };
            Marshal.StructureToPtr(data, dataPointer, false);
            Guid action = GenericVerifyV2;
            int result = WinVerifyTrust(IntPtr.Zero, ref action, dataPointer);
            data.StateAction = 2;
            Marshal.StructureToPtr(data, dataPointer, false);
            _ = WinVerifyTrust(IntPtr.Zero, ref action, dataPointer);
            return result;
        }
        finally
        {
            Marshal.FreeHGlobal(dataPointer);
            Marshal.FreeHGlobal(filePointer);
            Marshal.FreeCoTaskMem(pathPointer);
        }
    }

    [DllImport("wintrust.dll", ExactSpelling = true)]
    private static extern int WinVerifyTrust(IntPtr window, ref Guid action, IntPtr data);

    [StructLayout(LayoutKind.Sequential)]
    private struct WinTrustFileInfo
    {
        public uint Size;
        public IntPtr FilePath;
        public IntPtr FileHandle;
        public IntPtr KnownSubject;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WinTrustData
    {
        public uint Size;
        public IntPtr PolicyCallbackData;
        public IntPtr SipClientData;
        public uint UiChoice;
        public uint RevocationChecks;
        public uint UnionChoice;
        public IntPtr File;
        public uint StateAction;
        public IntPtr StateData;
        public IntPtr UrlReference;
        public uint ProviderFlags;
        public uint UiContext;
        public IntPtr SignatureSettings;
    }
}
