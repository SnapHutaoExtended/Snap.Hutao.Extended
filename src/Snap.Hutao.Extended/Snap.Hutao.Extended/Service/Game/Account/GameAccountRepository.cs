// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Database;
using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;

namespace Snap.Hutao.Extended.Service.Game.Account;

[Service(ServiceLifetime.Singleton, typeof(IGameAccountRepository))]
public sealed partial class GameAccountRepository : IGameAccountRepository
{
    [GeneratedConstructor]
    public partial GameAccountRepository(IServiceProvider serviceProvider);

    public partial IServiceProvider ServiceProvider { get; }

    public ObservableReorderableDbCollection<GameAccount> GetGameAccountCollection()
    {
        return this.ReadAll().ToObservableReorderableDbCollection(ServiceProvider);
    }

    public void AddGameAccount(GameAccount gameAccount)
    {
        this.Add(gameAccount);
    }

    public void UpdateGameAccount(GameAccount gameAccount)
    {
        this.Update(gameAccount);
    }

    public void RemoveGameAccountById(Guid id)
    {
        this.DeleteByInnerId(id);
    }
}