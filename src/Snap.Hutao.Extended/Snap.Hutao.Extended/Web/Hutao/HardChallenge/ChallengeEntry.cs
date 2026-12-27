// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hutao.HardChallenge;

public sealed class ChallengeEntry
{
    public required int Difficulty { get; init; }

    public required int Seconds { get; init; }

    public required uint[] AvatarIds { get; init; }
}
