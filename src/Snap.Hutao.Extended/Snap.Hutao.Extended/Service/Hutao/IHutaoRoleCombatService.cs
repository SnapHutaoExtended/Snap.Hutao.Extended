// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Hutao.RoleCombat;

namespace Snap.Hutao.Extended.Service.Hutao;

public interface IHutaoRoleCombatService
{
    ValueTask<RoleCombatStatisticsItem> GetRoleCombatStatisticsItemAsync(bool last = false);
}