// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.Yae.Achievement;

namespace Snap.Hutao.Extended.Service.Feature;

public interface IFeatureService
{
    ValueTask<AchievementFieldId?> GetAchievementFieldIdAsync(string tag);
}