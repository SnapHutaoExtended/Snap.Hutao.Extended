// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Database;
using BindingUser = Snap.Hutao.Extended.ViewModel.User.User;
using EntityUser = Snap.Hutao.Extended.Model.Entity.User;

namespace Snap.Hutao.Extended.Service.User;

public interface IUserCollectionService
{
    ValueTask<AdvancedDbCollectionView<BindingUser, EntityUser>> GetUsersAsync();

    ValueTask<AdvancedDbCollectionView<BindingUser, EntityUser>> GetUsersAsync(CancellationToken token) => GetUsersAsync();

    ValueTask RemoveUserAsync(BindingUser user);

    ValueTask<ValueResult<UserOptionResultKind, string?>> TryCreateAndAddUserFromInputCookieAsync(InputCookie inputCookie);

    ValueTask<bool> RetryResumeUninitializedUsersAsync(CancellationToken token = default);
}
