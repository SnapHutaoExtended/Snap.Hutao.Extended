// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.ActCalendar;

public sealed class CardPoolAvatar : CardPoolItem
{
    [JsonPropertyName("id")]
    public required AvatarId Id { get; set; }

    [JsonPropertyName("element")]
    [JsonConverter(typeof(JsonStringEnumConverter<ElementName>))]
    public required ElementName Element { get; init; }

    [JsonPropertyName("is_invisible")]
    public required bool IsInvisible { get; set; }
}
