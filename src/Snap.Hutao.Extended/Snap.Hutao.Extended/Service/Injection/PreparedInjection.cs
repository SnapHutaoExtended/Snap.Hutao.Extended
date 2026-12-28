// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Service.Injection;

public sealed class PreparedInjection
{
    public required string SessionDirectory { get; init; }

    public required string IslandDllPath { get; init; }

    public required string FullTrustPath { get; init; }

    public required string GameVersion { get; init; }

    public required string Lease { get; init; }

    public required string ArtifactSha256 { get; init; }
}
