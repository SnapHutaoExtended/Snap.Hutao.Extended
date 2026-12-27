// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Web.Hutao.SpiralAbyss;

public sealed class WeaponCollocation : WeaponBuild
{
    public List<ItemRate<AvatarId, double>> Avatars { get; set; } = default!;
}