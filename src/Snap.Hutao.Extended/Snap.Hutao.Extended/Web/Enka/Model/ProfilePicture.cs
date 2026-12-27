// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Primitive;

namespace Snap.Hutao.Extended.Web.Enka.Model;

public sealed class ProfilePicture
{
    [JsonPropertyName("id")]
    public ProfilePictureId Id { get; set; }

    [JsonPropertyName("avatarId")]
    public AvatarId AvatarId { get; set; }

    [JsonPropertyName("costumeId")]
    public CostumeId CostumeId { get; set; }
}