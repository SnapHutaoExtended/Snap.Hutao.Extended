// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.ExceptionService;
using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Model.Metadata;
using Snap.Hutao.Extended.Model.Metadata.Abstraction;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.ViewModel.GachaLog;
using Snap.Hutao.Extended.Web.Hoyolab.Hk4e.Event.GachaInfo;
using Snap.Hutao.Extended.Web.Hutao.GachaLog;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.GachaLog.Factory;

public sealed class HutaoStatisticsFactory
{
    private readonly HutaoStatisticsFactoryMetadataContext context;
    private readonly GachaEvent? avatarEvent;
    private readonly GachaEvent? avatarEvent2;
    private readonly GachaEvent? weaponEvent;
    private readonly GachaEvent? chronicledEvent;

    public HutaoStatisticsFactory(HutaoStatisticsFactoryMetadataContext context)
    {
        this.context = context;

        // Sort the events by time, make next action take O(n) in average
        ImmutableArray<GachaEvent> events = context.GachaEvents.Sort(static (x, y) => x.From.CompareTo(y.From));

        DateTimeOffset now = DateTimeOffset.UtcNow;

        // During banner transitions, individual pools can be absent.
        avatarEvent = events.LastOrDefault(g => g.From <= now && g.To >= now && g.Type is GachaType.ActivityAvatar);
        avatarEvent2 = events.LastOrDefault(g => g.From <= now && g.To >= now && g.Type is GachaType.SpecialActivityAvatar);
        weaponEvent = events.LastOrDefault(g => g.From <= now && g.To >= now && g.Type is GachaType.ActivityWeapon);
        chronicledEvent = events.LastOrDefault(g => g.From <= now && g.To >= now && g.Type is GachaType.ActivityCity);
    }

    public HutaoStatistics Create(GachaEventStatistics raw)
    {
        return new()
        {
            AvatarEvent = avatarEvent is null ? null : CreateWishSummary(avatarEvent, raw.AvatarEvent),
            AvatarEvent2 = avatarEvent2 is null ? null : CreateWishSummary(avatarEvent2, raw.AvatarEvent2),
            WeaponEvent = weaponEvent is null ? null : CreateWishSummary(weaponEvent, raw.WeaponEvent),
            Chronicled = chronicledEvent is null ? null : CreateWishSummary(chronicledEvent, raw.Chronicled),
        };
    }

    private HutaoWishSummary CreateWishSummary(GachaEvent gachaEvent, List<ItemCount> items)
    {
        List<StatisticsItem> upItems = [];
        List<StatisticsItem> orangeItems = [];
        List<StatisticsItem> purpleItems = [];
        List<StatisticsItem> blueItems = [];

        foreach (ItemCount item in items)
        {
            IStatisticsItemConvertible? source = item.Item.StringLength switch
            {
                8U => context.IdAvatarMap.GetValueOrDefault((AvatarId)item.Item),
                5U => context.IdWeaponMap.GetValueOrDefault((WeaponId)item.Item),
                _ => null,
            };
            if (source is null || item.Count is 0 or > int.MaxValue)
            {
                continue;
            }

            StatisticsItem statisticsItem = source.ToStatisticsItem((int)item.Count);

            // Put UP items to a separate list
            if (gachaEvent.UpOrangeList.Contains(item.Item) || gachaEvent.UpPurpleList.Contains(item.Item))
            {
                upItems.Add(statisticsItem);
            }
            else
            {
                List<StatisticsItem> list = statisticsItem.Quality switch
                {
                    QualityType.QUALITY_ORANGE => orangeItems,
                    QualityType.QUALITY_PURPLE => purpleItems,
                    QualityType.QUALITY_BLUE => blueItems,
                    _ => throw HutaoException.NotSupported("Unexpected item quality type."),
                };

                list.Add(statisticsItem);
            }
        }

        return new(
            gachaEvent,
            [.. upItems.OrderByDescending(i => i.Quality).ThenByDescending(i => i.Count)],
            [.. orangeItems.OrderByDescending(i => i.Count)],
            [.. purpleItems.OrderByDescending(i => i.Count)],
            [.. blueItems.OrderByDescending(i => i.Count)]);
    }
}
