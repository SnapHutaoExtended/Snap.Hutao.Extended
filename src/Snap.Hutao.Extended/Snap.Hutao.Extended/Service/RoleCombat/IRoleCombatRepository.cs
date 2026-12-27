// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;
using System.Collections.Frozen;

namespace Snap.Hutao.Extended.Service.RoleCombat;

public interface IRoleCombatRepository : IRepository<RoleCombatEntry>
{
    void AddRoleCombatEntry(RoleCombatEntry entry);

    FrozenDictionary<uint, RoleCombatEntry> GetRoleCombatEntryMapByUid(string uid);

    void UpdateRoleCombatEntry(RoleCombatEntry entry);
}