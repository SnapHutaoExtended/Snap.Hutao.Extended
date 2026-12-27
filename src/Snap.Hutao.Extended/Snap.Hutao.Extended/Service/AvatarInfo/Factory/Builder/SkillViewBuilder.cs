// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.AvatarProperty;

namespace Snap.Hutao.Extended.Service.AvatarInfo.Factory.Builder;

public sealed class SkillViewBuilder : ISkillViewBuilder
{
    public SkillView View { get; } = new();
}