// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Model;

public interface INameIconSide<out TIcon> : INameIcon<TIcon>
{
    TIcon SideIcon { get; }
}