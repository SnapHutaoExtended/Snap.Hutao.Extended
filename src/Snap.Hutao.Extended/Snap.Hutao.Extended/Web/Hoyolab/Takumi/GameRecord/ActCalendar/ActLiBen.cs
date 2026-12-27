// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.ActCalendar;

public sealed partial class ActLiBen : Act
{
    [JsonPropertyName("liben_detail")]
    public required ActLiBenDetail LiBenDetail { get; init; }
}