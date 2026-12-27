// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Entity.Extension;

namespace Snap.Hutao.Extended.ViewModel.User;

public static class UserExtension
{
    extension(User user)
    {
        public bool TryUpdateFingerprint(string? deviceFp)
        {
            return user.Entity.TryUpdateFingerprint(deviceFp);
        }
    }
}