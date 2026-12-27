// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata.Monster;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableArray;

public interface IMetadataArrayMonsterSource
{
    ImmutableArray<Monster> Monsters { get; set; }
}