// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.ActCalendar;

public sealed partial class ActDouble : Act
{
    [JsonPropertyName("double_detail")]
    public required ActDoubleDetail DoubleDetail { get; init; }
}