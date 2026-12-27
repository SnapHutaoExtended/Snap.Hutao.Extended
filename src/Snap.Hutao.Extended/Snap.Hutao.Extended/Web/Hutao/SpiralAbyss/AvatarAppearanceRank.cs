// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Web.Hutao.SpiralAbyss;

public sealed class AvatarAppearanceRank
{
    public int Floor { get; set; }

    public List<ItemRate<AvatarId, double>> Ranks { get; set; } = default!;
}