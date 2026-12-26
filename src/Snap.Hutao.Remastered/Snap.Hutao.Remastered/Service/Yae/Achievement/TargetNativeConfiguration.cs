// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using System.Collections.Immutable;

namespace Snap.Hutao.Remastered.Service.Yae.Achievement;

public sealed class TargetNativeConfiguration
{
    public required uint StoreCmdId { get; init; }

    public required uint AchievementCmdId { get; init; }

    public uint? AvatarCmdId { get; init; }

    public required uint DoCmd { get; init; }

    public required uint UpdateNormalProperty { get; init; }

    public required uint NewString { get; init; }

    public required uint FindGameObject { get; init; }

    public required uint EventSystemUpdate { get; init; }

    public required uint SimulatePointerClick { get; init; }

    public required uint ToInt32 { get; init; }

    public required uint TcpStatePtr { get; init; }

    public required uint SharedInfoPtr { get; init; }

    public required uint Decompress { get; init; }

    public ImmutableArray<uint> GetBackpackCommandIds()
    {
        return AvatarCmdId is uint avatar ? [StoreCmdId, avatar] : [StoreCmdId];
    }

    public static TargetNativeConfiguration Create(NativeConfiguration config, bool isOversea)
    {
        MethodRva methodRva = isOversea ? config.MethodRva.Oversea : config.MethodRva.Chinese;

        return new()
        {
            StoreCmdId = config.StoreCmdId,
            AchievementCmdId = config.AchievementCmdId,
            AvatarCmdId = config.AvatarCmdId is > 0 && config.AvatarCmdId != config.StoreCmdId && config.AvatarCmdId != config.AchievementCmdId
                ? config.AvatarCmdId
                : null,

            // Method RVAs
            DoCmd = methodRva.DoCmd,
            UpdateNormalProperty = methodRva.UpdateNormalProperty,
            NewString = methodRva.NewString,
            FindGameObject = methodRva.FindGameObject,
            EventSystemUpdate = methodRva.EventSystemUpdate,
            SimulatePointerClick = methodRva.SimulatePointerClick,
            ToInt32 = methodRva.ToInt32,
            TcpStatePtr = methodRva.TcpStatePtr,
            SharedInfoPtr = methodRva.SharedInfoPtr,
            Decompress = methodRva.Decompress,
        };
    }
}
