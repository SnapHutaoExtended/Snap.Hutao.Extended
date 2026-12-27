// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Response;

namespace Snap.Hutao.Extended.Web.Hoyolab.Takumi.Event.Calculate;

public sealed partial class FurnitureListWrapper : ListWrapper<Item>
{
    [JsonPropertyName("not_calc_list")]
    public List<Item>? NotCalculateList { get; set; }
}