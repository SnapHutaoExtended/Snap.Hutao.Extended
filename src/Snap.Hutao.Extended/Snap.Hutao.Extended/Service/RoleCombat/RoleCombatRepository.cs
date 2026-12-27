// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;
using System.Collections.Frozen;

using Snap.Hutao.Extended.Core.Database;

namespace Snap.Hutao.Extended.Service.RoleCombat;

[Service(ServiceLifetime.Singleton, typeof(IRoleCombatRepository))]
public sealed partial class RoleCombatRepository : IRoleCombatRepository
{
    [GeneratedConstructor]
    public partial RoleCombatRepository(IServiceProvider serviceProvider);

    public partial IServiceProvider ServiceProvider { get; }

    public FrozenDictionary<uint, RoleCombatEntry> GetRoleCombatEntryMapByUid(string uid)
    {
        return this.WithDatabase(context => AppDbQueries.RoleCombatByUid(context, uid)).ToFrozenDictionary(e => e.ScheduleId);
    }

    public void UpdateRoleCombatEntry(RoleCombatEntry entry)
    {
        this.Update(entry);
    }

    public void AddRoleCombatEntry(RoleCombatEntry entry)
    {
        this.Add(entry);
    }
}