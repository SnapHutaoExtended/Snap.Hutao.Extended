// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.AvatarProperty;

namespace Snap.Hutao.Extended.Service.AvatarInfo.Factory.Builder;

public sealed class AvatarViewBuilder : IAvatarViewBuilder
{
    public AvatarView View { get; } = new();
}