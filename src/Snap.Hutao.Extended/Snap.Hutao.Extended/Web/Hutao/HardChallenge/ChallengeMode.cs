// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hutao.HardChallenge;

public sealed class ChallengeMode
{
    public required int PlayerCount { get; init; }

    public required ChallengeDifficulty[] Difficulties { get; init; }

    public required SpiralAbyss.ItemRate<uint, double>[] AvatarRates { get; init; }
}
