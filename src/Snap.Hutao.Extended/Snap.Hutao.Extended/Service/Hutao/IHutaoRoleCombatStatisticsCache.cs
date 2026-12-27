// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.Complex;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Hutao;

public interface IHutaoRoleCombatStatisticsCache
{
    int RecordTotal { get; }

    int LastRecordTotal { get; }

    ImmutableArray<AvatarView> LastAvatarAppearances { get; }

    ImmutableArray<AvatarView> AvatarAppearances { get; }

    ValueTask InitializeForRoleCombatViewAsync(HutaoRoleCombatStatisticsMetadataContext context);
}