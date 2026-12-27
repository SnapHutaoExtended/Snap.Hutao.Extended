// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Abstraction;
using Snap.Hutao.Extended.ViewModel.AvatarProperty;

namespace Snap.Hutao.Extended.Service.AvatarInfo.Factory.Builder;

public interface INameIconDescriptionBuilder<out T> : IBuilder
    where T : NameIconDescription
{
    T View { get; }
}