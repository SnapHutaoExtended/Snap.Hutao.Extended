// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Collection.Generic;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.ViewModel.Cultivation;

namespace Snap.Hutao.Extended.Service.Cultivation;

public sealed class StatisticsCultivateItemComparer : DelegatingPropertyComparer<StatisticsCultivateItem, MaterialId>
{
    private static readonly LazySlim<StatisticsCultivateItemComparer> LazyShared = new(() => new());

    private StatisticsCultivateItemComparer()
        : base(static i => i.Inner.Id, MaterialIdComparer.Shared)
    {
    }

    public static StatisticsCultivateItemComparer Shared { get => LazyShared.Value; }
}