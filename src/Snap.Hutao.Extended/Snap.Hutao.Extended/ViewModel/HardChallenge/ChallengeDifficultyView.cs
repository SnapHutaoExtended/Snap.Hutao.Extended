// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Web.Hutao.HardChallenge;
using System.Globalization;

namespace Snap.Hutao.Extended.ViewModel.HardChallenge;

[BindableCustomPropertyProvider]
public sealed partial class ChallengeDifficultyView(ChallengeDifficulty entry)
{
    public string Name { get; } = ((HardChallengeDifficultyLevel)entry.Difficulty).GetLocalizedDescription(SH.ResourceManager, CultureInfo.CurrentCulture) ?? entry.Difficulty.ToString(CultureInfo.CurrentCulture);

    public int Count { get; } = entry.PlayerCount;

    public string Average { get; } = SH.FormatViewModelHardChallengeSeconds(entry.AverageSeconds.ToString("0.#", CultureInfo.CurrentCulture));

    public string Fastest { get; } = SH.FormatViewModelHardChallengeSeconds(entry.FastestSeconds);
}
