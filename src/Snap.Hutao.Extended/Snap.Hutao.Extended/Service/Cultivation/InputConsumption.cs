// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity.Primitive;
using Snap.Hutao.Extended.Service.Cultivation.Consumption;
using System.Collections.Immutable;
using CalculateItem = Snap.Hutao.Extended.Web.Hoyolab.Takumi.Event.Calculate.Item;

namespace Snap.Hutao.Extended.Service.Cultivation;

public sealed class InputConsumption
{
    public required CultivateType Type { get; init; }

    public required uint ItemId { get; init; }

    public required ImmutableArray<CalculateItem> Items { get; init; }

    public required LevelInformation LevelInformation { get; init; }

    public required ConsumptionSaveStrategyKind Strategy { get; init; }
}