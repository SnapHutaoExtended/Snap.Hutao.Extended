// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Model.Calculable;

public interface ICalculableAvatar : ICalculablePromoteLevel
{
    AvatarId AvatarId { get; }

    ImmutableArray<ICalculableSkill> Skills { get; }
}