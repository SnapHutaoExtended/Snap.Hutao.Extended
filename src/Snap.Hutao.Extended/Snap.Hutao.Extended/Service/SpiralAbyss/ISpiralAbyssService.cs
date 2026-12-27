// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.SpiralAbyss;
using Snap.Hutao.Extended.ViewModel.User;
using System.Collections.ObjectModel;

namespace Snap.Hutao.Extended.Service.SpiralAbyss;

public interface ISpiralAbyssService
{
    ValueTask<ObservableCollection<SpiralAbyssView>> GetSpiralAbyssViewCollectionAsync(SpiralAbyssMetadataContext context, UserAndUid userAndUid);

    ValueTask RefreshSpiralAbyssAsync(SpiralAbyssMetadataContext context, UserAndUid userAndUid);
}