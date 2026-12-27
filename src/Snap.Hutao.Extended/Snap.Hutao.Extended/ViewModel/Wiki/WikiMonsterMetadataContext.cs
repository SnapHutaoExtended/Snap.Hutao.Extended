// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Model.Metadata;
using Snap.Hutao.Extended.Model.Metadata.Item;
using Snap.Hutao.Extended.Model.Metadata.Monster;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableArray;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableDictionary;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.ViewModel.Wiki;

public sealed class WikiMonsterMetadataContext : IMetadataContext,
    IMetadataDictionaryLevelMonsterGrowCurveSource,
    IMetadataArrayMonsterSource,
    IMetadataDictionaryIdDisplayItemAndMaterialSource
{
    public ImmutableDictionary<Level, TypeValueCollection<GrowCurveType, float>> LevelDictionaryMonsterGrowCurveMap { get; set; } = default!;

    public ImmutableArray<Monster> Monsters { get; set; } = default!;

    public ImmutableDictionary<MaterialId, DisplayItem> IdDisplayItemAndMaterialMap { get; set; } = default!;
}