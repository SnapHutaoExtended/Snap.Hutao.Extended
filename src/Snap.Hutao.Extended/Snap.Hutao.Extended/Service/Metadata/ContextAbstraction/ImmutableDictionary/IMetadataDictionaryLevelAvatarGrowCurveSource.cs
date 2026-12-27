// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Model.Metadata;
using Snap.Hutao.Extended.Model.Primitive;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableDictionary;

public interface IMetadataDictionaryLevelAvatarGrowCurveSource
{
    ImmutableDictionary<Level, TypeValueCollection<GrowCurveType, float>> LevelDictionaryAvatarGrowCurveMap { get; set; }
}