// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Model.Metadata;

[ProtoContract]
[ProtoInclude(100, typeof(Snap.Hutao.Extended.Model.Metadata.Achievement.Reward))]
public class IdCount
{
    [ProtoMember(1)]
    public MaterialId Id { get; init; }

    [ProtoMember(2)]
    public uint Count { get; init; }
}
