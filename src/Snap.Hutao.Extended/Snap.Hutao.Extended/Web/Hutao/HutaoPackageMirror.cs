// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Text.Json.Converter;

namespace Snap.Hutao.Extended.Web.Hutao;

public sealed class HutaoPackageMirror
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = default!;

    [JsonPropertyName("mirror_name")]
    public string MirrorName { get; set; } = default!;

    [JsonConverter(typeof(NameEnumConverter<HutaoPackageMirrorType>))]
    [JsonPropertyName("mirror_type")]
    public HutaoPackageMirrorType MirrorType { get; set; }
}
