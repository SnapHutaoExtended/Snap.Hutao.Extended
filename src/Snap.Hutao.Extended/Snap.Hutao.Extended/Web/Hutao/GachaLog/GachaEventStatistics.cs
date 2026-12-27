// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Web.Hutao.GachaLog;

/// <summary>
/// 祈愿活动统计
/// </summary>
public sealed class GachaEventStatistics
{
    /// <summary>
    /// 角色活动1
    /// </summary>
    public List<ItemCount> AvatarEvent { get; set; } = [];

    /// <summary>
    /// 角色活动2
    /// </summary>
    public List<ItemCount> AvatarEvent2 { get; set; } = [];

    /// <summary>
    /// 武器活动
    /// </summary>
    public List<ItemCount> WeaponEvent { get; set; } = [];

    /// <summary>
    /// 集录祈愿
    /// </summary>
    public List<ItemCount> Chronicled { get; set; } = [];
}