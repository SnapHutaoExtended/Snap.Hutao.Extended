// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;
using System.Collections.Immutable;

using Snap.Hutao.Extended.Core.Database;

namespace Snap.Hutao.Extended.Service.Inventory;

[Service(ServiceLifetime.Singleton, typeof(IInventoryRepository))]
public sealed partial class InventoryRepository : IInventoryRepository
{
    [GeneratedConstructor]
    public partial InventoryRepository(IServiceProvider serviceProvider);

    public partial IServiceProvider ServiceProvider { get; }

    public void RemoveInventoryItemRangeByProjectId(Guid projectId)
    {
        this.WithDatabase(context => AppDbQueries.DeleteInventoryByProject(context, projectId));
    }

    public void AddInventoryItemRangeByProjectId(IEnumerable<InventoryItem> items)
    {
        this.AddRange(items);
    }

    public void UpdateInventoryItem(InventoryItem item)
    {
        this.Update(item);
    }

    public ImmutableArray<InventoryItem> GetInventoryItemImmutableArrayByProjectId(Guid projectId)
    {
        return this.WithDatabase(context => AppDbQueries.InventoryByProject(context, projectId)).ToImmutableArray();
    }

    public ImmutableDictionary<uint, InventoryItem> GetInventoryItemImmutableDictionaryByProjectId(Guid projectId)
    {
        return this.WithDatabase(context => AppDbQueries.InventoryByProject(context, projectId)).ToImmutableDictionary(i => i.ItemId);
    }
}