// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Model.Metadata.Reliquary;

[ProtoContract]
public class ReliquaryMainAffix
{
    [ProtoMember(1)]
    public ReliquaryMainAffixId Id { get; init; }

    [ProtoMember(2)]
    public FightProperty Type { get; init; }
}
