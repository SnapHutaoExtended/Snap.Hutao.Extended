// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Data;

namespace Snap.Hutao.Extended.Core.Database;

public interface IAdvancedDbCollectionView<TEntity> : IAdvancedCollectionView<TEntity>
    where TEntity : class, IPropertyValuesProvider
{
    IDisposable SuppressChangeCurrentItem();
}