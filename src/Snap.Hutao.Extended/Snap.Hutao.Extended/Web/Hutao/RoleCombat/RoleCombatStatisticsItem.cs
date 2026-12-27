// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Web.Hutao.SpiralAbyss;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Web.Hutao.RoleCombat;

public sealed class RoleCombatStatisticsItem
{
    public int RecordTotal { get; init; }

    public ImmutableArray<ItemRate<AvatarId, double>> BackupAvatarRates { get; init; }
}