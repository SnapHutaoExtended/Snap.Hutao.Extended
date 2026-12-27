// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Database;
using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Service.Yae.PlayerStore;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Backpack;

public interface IBackpackService
{
    ValueTask<IAdvancedDbCollectionView<BackpackArchive>> GetArchiveCollectionAsync();

    BackpackRefreshResult RefreshByEmbeddedYae(BackpackArchive archive, PlayerStoreResult storeResult);

    void RemoveArchive(BackpackArchive archive);

    BackpackArchive AddArchive(string name);

    ImmutableArray<BackpackItem> GetBackpackItemImmutableArrayByArchiveId(Guid archiveId);

    BackpackReliquaryScoreConfig GetActiveReliquaryScoreConfig();

    ImmutableArray<BackpackReliquaryScoreConfig> GetAllReliquaryScoreConfigs();

    BackpackReliquaryScoreConfig CreatePreset(ReliquaryScoreConfigPreset preset);

    BackpackReliquaryScoreConfig SaveReliquaryScoreConfig(BackpackReliquaryScoreConfig config);

    void DeleteReliquaryScoreConfig(Guid configId);
}
