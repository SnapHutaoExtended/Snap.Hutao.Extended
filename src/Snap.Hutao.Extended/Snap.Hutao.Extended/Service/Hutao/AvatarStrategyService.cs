// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Web.Hutao.Strategy;
using Snap.Hutao.Extended.Web.Response;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Hutao;

[Service(ServiceLifetime.Singleton, typeof(IAvatarStrategyService))]
public sealed partial class AvatarStrategyService : IAvatarStrategyService
{
    private readonly AsyncKeyedLock<AvatarId> strategyLock = new();
    private readonly IAvatarStrategyRepository repository;
    private readonly IServiceProvider serviceProvider;

    [GeneratedConstructor]
    public partial AvatarStrategyService(IServiceProvider serviceProvider);

    public async ValueTask<AvatarStrategy?> GetStrategyByAvatarId(AvatarId avatarId)
    {
        using (await strategyLock.LockAsync(avatarId).ConfigureAwait(false))
        {
            AvatarStrategy? saved = repository.GetStrategyByAvatarId(avatarId);
            if (saved is { ChineseStrategyId: > 0, OverseaStrategyId: > 0 })
            {
                return saved;
            }

            using IServiceScope scope = serviceProvider.CreateScope();
            HutaoStrategyClient client = scope.ServiceProvider.GetRequiredService<HutaoStrategyClient>();
            Response<ImmutableDictionary<AvatarId, Strategy>> response = await client.GetStrategyItemAsync(avatarId).ConfigureAwait(false);
            if (!ResponseValidator.TryValidate(response, scope.ServiceProvider, out ImmutableDictionary<AvatarId, Strategy>? dictionary)
                || !dictionary.TryGetValue(avatarId, out Strategy? data))
            {
                return saved;
            }

            int chinese = data.MysStrategyId is > 0 ? data.MysStrategyId.Value : saved?.ChineseStrategyId ?? 0;
            int international = data.HoyolabStrategyId is > 0 ? data.HoyolabStrategyId.Value : saved?.OverseaStrategyId ?? 0;
            if ((chinese == 0 && international == 0) || (saved?.ChineseStrategyId == chinese && saved.OverseaStrategyId == international))
            {
                return saved;
            }

            AvatarStrategy strategy = new()
            {
                AvatarId = avatarId,
                ChineseStrategyId = chinese,
                OverseaStrategyId = international,
            };
            if (saved is null)
            {
                repository.AddStrategy(strategy);
            }
            else
            {
                repository.UpdateStrategy(strategy);
            }

            return strategy;
        }
    }
}
