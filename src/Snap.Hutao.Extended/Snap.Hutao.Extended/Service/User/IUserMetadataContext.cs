// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableArray;

namespace Snap.Hutao.Extended.Service.User;

public interface IUserMetadataContext : IMetadataContext,
    IMetadataArrayProfilePictureSource;
