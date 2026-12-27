// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hutao.HardChallenge;

public sealed class ChallengeSubmission
{
    public required uint ScheduleId { get; init; }

    public required string Uid { get; init; }

    public required ChallengeEntry? SinglePlayer { get; init; }

    public required ChallengeEntry? MultiPlayer { get; init; }
}
