// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.
using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Model.Metadata;
using Snap.Hutao.Extended.Model.Primitive;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.ViewModel.Wiki;

public sealed class BaseValueInfoMetadataContext
{
    public required ImmutableDictionary<Level, TypeValueCollection<GrowCurveType, float>> GrowCurveMap { get; set; }

    public required ImmutableDictionary<PromoteLevel, Promote>? PromoteMap { get; set; }
}