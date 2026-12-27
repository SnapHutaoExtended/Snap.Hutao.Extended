// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.IO;

namespace Snap.Hutao.Extended.Service.Git;

public interface IGitRepositoryService
{
    ValueTask<ValueResult<bool, ValueDirectory>> EnsureRepositoryAsync(string name, CancellationToken token = default);
}
