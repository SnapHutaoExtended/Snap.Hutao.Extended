// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Hoyolab;
using Snap.Hutao.Extended.Web.Hoyolab.Hk4e.Common.Announcement;

namespace Snap.Hutao.Extended.Service.Announcement;

public interface IAnnouncementService
{
    ValueTask<AnnouncementWrapper?> GetAnnouncementWrapperAsync(string languageCode, Region region, CancellationToken token = default);
}