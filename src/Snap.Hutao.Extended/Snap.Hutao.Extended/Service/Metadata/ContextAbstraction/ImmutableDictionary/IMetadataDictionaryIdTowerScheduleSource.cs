// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata.Tower;
using Snap.Hutao.Extended.Model.Primitive;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableDictionary;

public interface IMetadataDictionaryIdTowerScheduleSource
{
    ImmutableDictionary<TowerScheduleId, TowerSchedule> IdTowerScheduleMap { get; set; }
}