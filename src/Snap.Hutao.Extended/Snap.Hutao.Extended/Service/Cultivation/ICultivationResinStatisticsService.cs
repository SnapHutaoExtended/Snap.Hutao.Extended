// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.Cultivation;

namespace Snap.Hutao.Extended.Service.Cultivation;

public interface ICultivationResinStatisticsService
{
    ValueTask<ResinStatistics> GetResinStatisticsAsync(IEnumerable<StatisticsCultivateItem> statisticsCultivateItems, CancellationToken token);
}