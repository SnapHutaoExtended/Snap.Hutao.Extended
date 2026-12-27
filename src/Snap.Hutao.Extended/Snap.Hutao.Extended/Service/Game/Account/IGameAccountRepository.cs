// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Database;
using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;

namespace Snap.Hutao.Extended.Service.Game.Account;

public interface IGameAccountRepository : IRepository<GameAccount>
{
    void AddGameAccount(GameAccount gameAccount);

    void RemoveGameAccountById(Guid id);

    ObservableReorderableDbCollection<GameAccount> GetGameAccountCollection();

    void UpdateGameAccount(GameAccount gameAccount);
}