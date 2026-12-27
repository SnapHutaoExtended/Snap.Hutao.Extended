// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using BindingUser = Snap.Hutao.Extended.ViewModel.User.User;

namespace Snap.Hutao.Extended.Service.User;

public sealed class UserRemovedMessage
{
    public UserRemovedMessage(BindingUser removedUser)
    {
        RemovedUser = removedUser;
    }

    public BindingUser RemovedUser { get; }
}