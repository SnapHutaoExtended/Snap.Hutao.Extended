// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata.Avatar;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableDictionary;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Hutao;

public sealed class HutaoRoleCombatStatisticsMetadataContext : IMetadataContext,
    IMetadataDictionaryIdAvatarWithPlayersSource
{
    public ImmutableDictionary<AvatarId, Avatar> IdAvatarMap { get; set; } = default!;
}