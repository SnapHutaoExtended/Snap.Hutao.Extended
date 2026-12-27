// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.SpiralAbyss;

namespace Snap.Hutao.Extended.Web.Hutao.SpiralAbyss.Post;

public sealed class SimpleRank
{
    private SimpleRank(SpiralAbyssRank rank)
    {
        AvatarId = rank.AvatarId;
        Value = rank.Value;
    }

    public AvatarId AvatarId { get; set; }

    public int Value { get; set; }

    public static SimpleRank? FromRank(SpiralAbyssRank? rank)
    {
        return rank is null ? null : new SimpleRank(rank);
    }
}
