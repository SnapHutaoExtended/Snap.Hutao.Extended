// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Web.Hutao.RoleCombat;
using Snap.Hutao.Extended.Web.Hutao.SpiralAbyss;
using System.Collections.Immutable;
using AvatarView = Snap.Hutao.Extended.ViewModel.Complex.AvatarView;

namespace Snap.Hutao.Extended.Service.Hutao;

[Service(ServiceLifetime.Scoped, typeof(IHutaoRoleCombatStatisticsCache))]
public sealed partial class HutaoRoleCombatStatisticsCache : StatisticsCache, IHutaoRoleCombatStatisticsCache
{
    private readonly IServiceProvider serviceProvider;

    [GeneratedConstructor]
    public partial HutaoRoleCombatStatisticsCache(IServiceProvider serviceProvider);

    public int RecordTotal { get; private set; }

    public ImmutableArray<AvatarView> AvatarAppearances { get; private set; } = [];

    public int LastRecordTotal { get; private set; }

    public ImmutableArray<AvatarView> LastAvatarAppearances { get; private set; } = [];

    [SuppressMessage("", "SH003")]
    public async ValueTask InitializeForRoleCombatViewAsync(HutaoRoleCombatStatisticsMetadataContext context)
    {
        using IServiceScope scope = serviceProvider.CreateScope();
        IHutaoRoleCombatService hutaoService = scope.ServiceProvider.GetRequiredService<IHutaoRoleCombatService>();
        RoleCombatStatisticsItem raw = await hutaoService.GetRoleCombatStatisticsItemAsync().ConfigureAwait(false);
        RoleCombatStatisticsItem last = await hutaoService.GetRoleCombatStatisticsItemAsync(last: true).ConfigureAwait(false);
        RecordTotal = raw.RecordTotal;
        LastRecordTotal = last.RecordTotal;
        IEnumerable<ItemRate<AvatarId, double>> currentRates = raw.BackupAvatarRates.EmptyIfDefault().Where(r => context.IdAvatarMap.ContainsKey(r.Item)).OrderByDescending(r => r.Rate);
        IEnumerable<ItemRate<AvatarId, double>> lastRates = last.BackupAvatarRates.EmptyIfDefault().Where(r => context.IdAvatarMap.ContainsKey(r.Item)).OrderByDescending(r => r.Rate);
        AvatarAppearances = [.. CurrentJoinLast(currentRates, lastRates, data => data.Item, (data, previous) => new AvatarView(context.IdAvatarMap[data.Item], data.Rate, previous?.Rate))];
        LastAvatarAppearances = [.. lastRates.Select(data => new AvatarView(context.IdAvatarMap[data.Item], data.Rate))];
    }
}
