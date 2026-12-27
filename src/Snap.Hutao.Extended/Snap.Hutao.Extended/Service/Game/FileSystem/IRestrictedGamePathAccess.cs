// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Property;
using Snap.Hutao.Extended.Service.Game.PathAbstraction;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Game.FileSystem;

public interface IRestrictedGamePathAccess
{
    IObservableProperty<GamePathEntry?> GamePathEntry { get; }

    IObservableProperty<ImmutableArray<GamePathEntry>> GamePathEntries { get; }

    AsyncReaderWriterLock GamePathLock { get; }
}