// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;
using System.Collections.Frozen;

using Snap.Hutao.Extended.Core.Database;

namespace Snap.Hutao.Extended.Service.HardChallenge;

[Service(ServiceLifetime.Singleton, typeof(IHardChallengeRepository))]
public sealed partial class HardChallengeRepository : IHardChallengeRepository
{
    [GeneratedConstructor]
    public partial HardChallengeRepository(IServiceProvider serviceProvider);

    public partial IServiceProvider ServiceProvider { get; }

    public FrozenDictionary<uint, HardChallengeEntry> GetHardChallengeMapByUid(string uid)
    {
        return this.WithDatabase(context => AppDbQueries.HardChallengeByUid(context, uid)).ToFrozenDictionary(e => e.ScheduleId);
    }

    public void UpdateHardChallengeEntry(HardChallengeEntry entry)
    {
        this.Update(entry);
    }

    public void AddHardChallengeEntry(HardChallengeEntry entry)
    {
        this.Add(entry);
    }
}