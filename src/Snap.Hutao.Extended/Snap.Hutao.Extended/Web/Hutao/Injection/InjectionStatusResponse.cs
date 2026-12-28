// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using System.Text.Json.Serialization;

namespace Snap.Hutao.Extended.Web.Hutao.Injection;

public sealed class InjectionStatusResponse
{
    [JsonPropertyName("allowed")]
    public bool Allowed { get; set; }

    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty;

    [JsonPropertyName("mode")]
    public string Mode { get; set; } = string.Empty;

    [JsonPropertyName("gameVersion")]
    public string GameVersion { get; set; } = string.Empty;

    [JsonPropertyName("protocolVersion")]
    public int ProtocolVersion { get; set; }

    [JsonPropertyName("lease")]
    public string? Lease { get; set; }

    [JsonPropertyName("artifact")]
    public InjectionArtifactStatus? Artifact { get; set; }
}

public sealed class InjectionArtifactStatus
{
    [JsonPropertyName("bundleFileName")]
    public string BundleFileName { get; set; } = string.Empty;

    [JsonPropertyName("bundleSha256")]
    public string BundleSha256 { get; set; } = string.Empty;

    [JsonPropertyName("bundleSize")]
    public long BundleSize { get; set; }

    [JsonPropertyName("fileName")]
    public string FileName { get; set; } = string.Empty;

    [JsonPropertyName("sha256")]
    public string Sha256 { get; set; } = string.Empty;

    [JsonPropertyName("size")]
    public long Size { get; set; }

    [JsonPropertyName("fullTrustFileName")]
    public string FullTrustFileName { get; set; } = string.Empty;

    [JsonPropertyName("fullTrustSha256")]
    public string FullTrustSha256 { get; set; } = string.Empty;

    [JsonPropertyName("fullTrustSize")]
    public long FullTrustSize { get; set; }
}
