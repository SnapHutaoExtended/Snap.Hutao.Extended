// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hutao.Algolia;

public sealed class AlgoliaRequestsWrapper
{
    [JsonPropertyName("requests")]
    public List<AlgoliaRequest> Requests { get; set; } = default!;
}