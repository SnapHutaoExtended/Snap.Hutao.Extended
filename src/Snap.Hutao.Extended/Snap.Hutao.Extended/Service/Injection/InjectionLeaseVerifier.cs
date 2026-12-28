// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Snap.Hutao.Extended.Service.Injection;

public static class InjectionLeaseVerifier
{
    public const int SupportedProtocolVersion = 1;

    private const string ExpectedIssuer = "Snap.Hutao.Extended.Server";

    private const string ExpectedAudience = "Snap.Hutao.Extended.Client";

    private const long MaximumLeaseLifetimeSeconds = 600;

    private const string PublicKeySpkiBase64 = "MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEnz4NLPv26TXXIpiscifaa5/h1kgD6Nm/iJMjv+q3tzg8sNjlAxLel9oMXVZEH4DHwaVqT1jPbIVefDSiB50cRw==";

    public static bool TryValidate(string? lease, string gameVersion, int protocolVersion, string artifactSha256, out string failureReason)
    {
        failureReason = string.Empty;
        if (string.IsNullOrWhiteSpace(lease))
        {
            failureReason = "LeaseMissing";
            return false;
        }

        string[] segments = lease.Split('.');
        if (segments.Length != 3)
        {
            failureReason = "LeaseMalformed";
            return false;
        }

        byte[] headerBytes;
        byte[] payloadBytes;
        byte[] signature;
        try
        {
            headerBytes = Base64UrlDecode(segments[0]);
            payloadBytes = Base64UrlDecode(segments[1]);
            signature = Base64UrlDecode(segments[2]);
        }
        catch (FormatException)
        {
            failureReason = "LeaseMalformed";
            return false;
        }

        try
        {
            using ECDsa verifier = ECDsa.Create();
            verifier.ImportSubjectPublicKeyInfo(Convert.FromBase64String(PublicKeySpkiBase64), out _);
            if (!verifier.VerifyData(Encoding.ASCII.GetBytes(segments[0] + "." + segments[1]), signature, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation))
            {
                failureReason = "LeaseSignatureInvalid";
                return false;
            }
        }
        catch (CryptographicException)
        {
            failureReason = "LeaseSignatureInvalid";
            return false;
        }

        try
        {
            using JsonDocument header = JsonDocument.Parse(headerBytes);
            if (!header.RootElement.TryGetProperty("alg", out JsonElement algorithm) || algorithm.ValueKind != JsonValueKind.String || algorithm.GetString() != "ES256")
            {
                failureReason = "LeaseMalformed";
                return false;
            }

            using JsonDocument payload = JsonDocument.Parse(payloadBytes);
            JsonElement root = payload.RootElement;
            if (root.ValueKind != JsonValueKind.Object || !TryGetString(root, "iss", out string? issuer) || !TryGetString(root, "aud", out string? audience) || !TryGetString(root, "sub", out string? subject) || !TryGetString(root, "dev", out string? deviceHash) || !TryGetString(root, "gv", out string? leasedGameVersion) || !TryGetString(root, "art", out string? artifactHash) || !TryGetString(root, "jti", out string? tokenId))
            {
                failureReason = "LeaseMalformed";
                return false;
            }

            if (issuer != ExpectedIssuer || audience != ExpectedAudience || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(tokenId))
            {
                failureReason = "LeaseVersionMismatch";
                return false;
            }

            if (!root.TryGetProperty("iat", out JsonElement issuedAtElement) || !issuedAtElement.TryGetInt64(out long issuedAt) || !root.TryGetProperty("nbf", out JsonElement notBeforeElement) || !notBeforeElement.TryGetInt64(out long notBefore) || !root.TryGetProperty("exp", out JsonElement expiresElement) || !expiresElement.TryGetInt64(out long expires) || !root.TryGetProperty("abi", out JsonElement protocolElement) || !protocolElement.TryGetUInt32(out uint leasedProtocol))
            {
                failureReason = "LeaseMalformed";
                return false;
            }

            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (expires <= now || notBefore > now + 5 || issuedAt > now + 30 || expires <= issuedAt || expires - issuedAt > MaximumLeaseLifetimeSeconds)
            {
                failureReason = expires <= now ? "LeaseExpired" : "LeaseNotYetValid";
                return false;
            }

            if (leasedProtocol != (uint)protocolVersion || leasedProtocol != SupportedProtocolVersion)
            {
                failureReason = "LeaseProtocolMismatch";
                return false;
            }

            if (!string.Equals(leasedGameVersion, gameVersion, StringComparison.Ordinal))
            {
                failureReason = "LeaseVersionMismatch";
                return false;
            }

            string expectedDeviceHash = ComputeCurrentDeviceHash();
            if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(deviceHash!.ToLowerInvariant()), Encoding.ASCII.GetBytes(expectedDeviceHash)))
            {
                failureReason = "LeaseDeviceMismatch";
                return false;
            }

            if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(artifactHash!.ToLowerInvariant()), Encoding.ASCII.GetBytes(artifactSha256.ToLowerInvariant())))
            {
                failureReason = "LeaseArtifactMismatch";
                return false;
            }

            return true;
        }
        catch (JsonException)
        {
            failureReason = "LeaseMalformed";
            return false;
        }
    }

    private static bool TryGetString(JsonElement root, string name, out string? value)
    {
        value = null;
        if (!root.TryGetProperty(name, out JsonElement element) || element.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        value = element.GetString();
        return !string.IsNullOrWhiteSpace(value);
    }

    private static string ComputeCurrentDeviceHash()
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(HutaoRuntime.DeviceId.Trim().ToLowerInvariant()));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static byte[] Base64UrlDecode(string value)
    {
        if (value.Length == 0)
        {
            throw new FormatException("Empty base64url segment.");
        }

        string normalized = value.Replace('-', '+').Replace('_', '/');
        normalized += (normalized.Length % 4) switch
        {
            2 => "==",
            3 => "=",
            0 => string.Empty,
            _ => throw new FormatException("Invalid base64url length."),
        };
        return Convert.FromBase64String(normalized);
    }
}
