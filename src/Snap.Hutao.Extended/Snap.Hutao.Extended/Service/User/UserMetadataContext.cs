// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata.Avatar;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.User;

public class UserMetadataContext : IUserMetadataContext
{
    public ImmutableArray<ProfilePicture> ProfilePictures { get; set; } = default!;
}
