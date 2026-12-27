// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Endpoint.Hutao;

public interface IHomaHardChallengeEndpoints : IHomaRootAccess
{
    string HardChallengeStatistics(bool last = false)
    {
        return $"{Root}/HardChallenge/Statistics?Last={last}";
    }

    string HardChallengeUpload()
    {
        return $"{Root}/HardChallenge/Upload";
    }
}
