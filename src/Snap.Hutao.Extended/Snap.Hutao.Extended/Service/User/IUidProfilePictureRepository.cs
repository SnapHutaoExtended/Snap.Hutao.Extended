// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Abstraction;

namespace Snap.Hutao.Extended.Service.User;

public interface IUidProfilePictureRepository : IRepository<UidProfilePicture>
{
    UidProfilePicture? SingleUidProfilePictureOrDefaultByUid(string uid);

    void UpdateUidProfilePicture(UidProfilePicture profilePicture);

    void DeleteUidProfilePictureByUid(string uid);
}