// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hutao.HardChallenge;

public sealed class ChallengeDifficulty
{
    public required int Difficulty { get; init; }

    public required int PlayerCount { get; init; }

    public required double AverageSeconds { get; init; }

    public required int FastestSeconds { get; init; }
}
