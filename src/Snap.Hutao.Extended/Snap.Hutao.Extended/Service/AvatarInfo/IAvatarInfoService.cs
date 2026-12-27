// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.AvatarInfo.Factory;
using Snap.Hutao.Extended.ViewModel.AvatarProperty;
using Snap.Hutao.Extended.ViewModel.User;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.AvatarInfo;

public interface IAvatarInfoService
{
    ValueTask<Summary?> GetSummaryAsync(SummaryFactoryMetadataContext context, UserAndUid userAndUid, RefreshOptionKind refreshOptionKind, CancellationToken token = default);

    ImmutableArray<AvatarReliquaryScoreSetting> GetAvatarReliquaryScoreSettings();

    void SaveAvatarReliquaryScoreSetting(AvatarReliquaryScoreSetting setting);
}