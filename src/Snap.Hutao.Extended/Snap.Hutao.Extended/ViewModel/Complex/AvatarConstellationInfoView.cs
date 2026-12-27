// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata.Avatar;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.ViewModel.Complex;

[WinRT.GeneratedBindableCustomProperty]
public sealed partial class AvatarConstellationInfoView : AvatarView
{
    public AvatarConstellationInfoView(Avatar avatar, double rate, double? lastRate)
        : base(avatar, rate, lastRate)
    {
    }

    public required ImmutableArray<RateAndDelta> Rates { get; init; }
}
