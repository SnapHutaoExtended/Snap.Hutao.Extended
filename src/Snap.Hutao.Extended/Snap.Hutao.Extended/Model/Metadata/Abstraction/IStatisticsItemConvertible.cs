// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.GachaLog;

namespace Snap.Hutao.Extended.Model.Metadata.Abstraction;

public interface IStatisticsItemConvertible
{
    StatisticsItem ToStatisticsItem(int count);
}