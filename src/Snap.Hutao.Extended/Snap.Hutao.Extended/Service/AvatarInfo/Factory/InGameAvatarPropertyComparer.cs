// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Collection.Generic;
using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.ViewModel.AvatarProperty;

namespace Snap.Hutao.Extended.Service.AvatarInfo.Factory;

public sealed class InGameAvatarPropertyComparer : DelegatingPropertyComparer<AvatarProperty, FightProperty>
{
    private static readonly LazySlim<InGameAvatarPropertyComparer> LazyShared = new(() => new());

    private InGameAvatarPropertyComparer()
        : base(static a => a.FightProperty, InGameFightPropertyComparer.Shared)
    {
    }

    public static InGameAvatarPropertyComparer Shared { get => LazyShared.Value; }
}