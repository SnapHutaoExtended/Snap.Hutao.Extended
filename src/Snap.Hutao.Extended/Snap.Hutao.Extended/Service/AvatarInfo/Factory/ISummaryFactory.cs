// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.ViewModel.AvatarProperty;

namespace Snap.Hutao.Extended.Service.AvatarInfo.Factory;

public interface ISummaryFactory
{
    ValueTask<Summary> CreateAsync(SummaryFactoryMetadataContext context, IEnumerable<Model.Entity.AvatarInfo> avatarInfos, CancellationToken token);
}