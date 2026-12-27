// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.ActCalendar;

public sealed partial class ActTower : Act
{
    [JsonPropertyName("tower_detail")]
    public required ActTowerDetail TowerDetail { get; init; }
}