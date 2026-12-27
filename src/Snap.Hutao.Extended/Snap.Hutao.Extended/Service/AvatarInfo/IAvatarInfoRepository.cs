// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;
using System.Collections.Immutable;
using EntityAvatarInfo = Snap.Hutao.Extended.Model.Entity.AvatarInfo;

namespace Snap.Hutao.Extended.Service.AvatarInfo;

public interface IAvatarInfoRepository : IRepository<EntityAvatarInfo>, IRepository<AvatarReliquaryScoreSetting>
{
    void RemoveAvatarInfoRangeByUid(string uid);

    ImmutableArray<EntityAvatarInfo> GetAvatarInfoImmutableArrayByUid(string uid);

    ImmutableArray<AvatarReliquaryScoreSetting> GetAvatarReliquaryScoreSettings();

    void SaveAvatarReliquaryScoreSetting(AvatarReliquaryScoreSetting setting);
}