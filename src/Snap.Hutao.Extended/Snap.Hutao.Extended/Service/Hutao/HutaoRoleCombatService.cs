// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Hutao.Response;
using Snap.Hutao.Extended.Web.Hutao.RoleCombat;

namespace Snap.Hutao.Extended.Service.Hutao;

[Service(ServiceLifetime.Scoped, typeof(IHutaoRoleCombatService))]
public sealed partial class HutaoRoleCombatService : ObjectCacheService, IHutaoRoleCombatService
{
    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial HutaoRoleCombatService(IServiceProvider serviceProvider);

    public override string TypeName { get; } = nameof(HutaoRoleCombatService);

    public async ValueTask<RoleCombatStatisticsItem> GetRoleCombatStatisticsItemAsync(bool last = false)
    {
        using (IServiceScope scope = ServiceProvider.CreateScope())
        {
            HutaoRoleCombatClient homaClient = scope.ServiceProvider.GetRequiredService<HutaoRoleCombatClient>();
            HutaoResponse<RoleCombatStatisticsItem> response = await homaClient.GetStatisticsAsync(last).ConfigureAwait(false);
            if (response is { ReturnCode: 0, Data: { } data })
            {
                return data;
            }

            return await FromCacheOrWebAsync(nameof(RoleCombatStatisticsItem), last, (_, _) => ValueTask.FromResult(response)).ConfigureAwait(false);
        }
    }
}