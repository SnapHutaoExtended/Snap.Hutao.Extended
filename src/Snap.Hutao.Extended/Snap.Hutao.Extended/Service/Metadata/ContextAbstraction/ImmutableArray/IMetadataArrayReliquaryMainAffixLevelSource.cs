// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata.Reliquary;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableArray;

public interface IMetadataArrayReliquaryMainAffixLevelSource
{
    ImmutableArray<ReliquaryMainAffixLevel> ReliquaryMainAffixLevels { get; set; }
}