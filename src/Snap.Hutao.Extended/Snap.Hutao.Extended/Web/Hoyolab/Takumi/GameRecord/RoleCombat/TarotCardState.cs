// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Response;

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.RoleCombat;

public sealed partial class TarotCardState : ListWrapper<TarotCard>
{
    [JsonPropertyName("total_num")]
    public required int TotalNumber { get; init; }

    [JsonPropertyName("curr_num")]
    public required int CurrentNumber { get; init; }
}