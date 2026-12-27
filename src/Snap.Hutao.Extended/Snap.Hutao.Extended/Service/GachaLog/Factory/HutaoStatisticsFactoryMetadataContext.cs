// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata;
using Snap.Hutao.Extended.Model.Metadata.Avatar;
using Snap.Hutao.Extended.Model.Metadata.Weapon;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableArray;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableDictionary;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.GachaLog.Factory;

public sealed class HutaoStatisticsFactoryMetadataContext : IMetadataContext,
    IMetadataDictionaryIdAvatarSource,
    IMetadataDictionaryIdWeaponSource,
    IMetadataArrayGachaEventSource
{
    public ImmutableDictionary<AvatarId, Avatar> IdAvatarMap { get; set; } = default!;

    public ImmutableDictionary<WeaponId, Weapon> IdWeaponMap { get; set; } = default!;

    public ImmutableArray<GachaEvent> GachaEvents { get; set; } = default!;
}