// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hutao.HardChallenge;

public sealed class ChallengeStatistics
{
    public required uint ScheduleId { get; init; }

    public required int RecordTotal { get; init; }

    public required ChallengeMode SinglePlayer { get; init; }

    public required ChallengeMode MultiPlayer { get; init; }
}
