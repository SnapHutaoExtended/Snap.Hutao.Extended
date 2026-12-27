// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.ActCalendar;

public sealed partial class ActExplore : Act
{
    [JsonPropertyName("explore_detail")]
    public required ActExploreDetail ExploreDetail { get; init; }
}