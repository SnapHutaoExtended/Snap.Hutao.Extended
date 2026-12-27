// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity.Primitive;
using Snap.Hutao.Extended.Model.Intrinsic;

namespace Snap.Hutao.Extended.Service.Game.Scheme;

public static class LaunchSchemeExtension
{
    extension(LaunchScheme scheme)
    {
        public SchemeType SchemeType
        {
            get => (scheme.Channel, scheme.IsOversea) switch
            {
                (ChannelType.Bili, false) => SchemeType.ChineseBilibili,
                (_, false) => SchemeType.ChineseOfficial,
                (_, true) => SchemeType.Oversea,
            };
        }
    }
}