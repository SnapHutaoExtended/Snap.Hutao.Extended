// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.ViewModel.GachaLog;

public sealed class HutaoStatistics
{
    public required HutaoWishSummary? AvatarEvent { get; init; }

    public required HutaoWishSummary? AvatarEvent2 { get; init; }

    public required HutaoWishSummary? WeaponEvent { get; init; }

    public required HutaoWishSummary? Chronicled { get; init; }

    public bool HasSamples => HasItems(AvatarEvent) || HasItems(AvatarEvent2) || HasItems(WeaponEvent) || HasItems(Chronicled);

    private static bool HasItems(HutaoWishSummary? summary)
    {
        return summary is not null && !(summary.UpItems.IsEmpty && summary.OrangeItems.IsEmpty && summary.PurpleItems.IsEmpty && summary.BlueItems.IsEmpty);
    }
}