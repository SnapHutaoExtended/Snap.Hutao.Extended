// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Model.Entity.Primitive;
using Snap.Hutao.Extended.Service.Game.Configuration;
using Snap.Hutao.Extended.UI.Xaml.Data;

namespace Snap.Hutao.Extended.Service.Game;

public interface IGameService
{
    ValueTask<GameAccount?> DetectGameAccountAsync(SchemeType scheme, Func<string, Task<ValueResult<bool, string?>>> providerNameCallback);

    ValueTask<ValueResult<bool, string>> GetGamePathAsync();

    ChannelOptions GetChannelOptions();

    ValueTask ModifyGameAccountAsync(GameAccount gameAccount, Func<string, Task<ValueResult<bool, string?>>> providerNameCallback);

    ValueTask RemoveGameAccountAsync(GameAccount gameAccount);

    GameAccount? DetectCurrentGameAccount(SchemeType scheme);

    ValueTask<IAdvancedCollectionView<GameAccount>> GetGameAccountCollectionAsync();
}