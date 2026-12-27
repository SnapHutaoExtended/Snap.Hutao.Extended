// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DataTransfer;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Service.AvatarInfo;
using Snap.Hutao.Extended.Service.Backpack;
using Snap.Hutao.Extended.Service.Cultivation;
using Snap.Hutao.Extended.Service.Metadata;
using Snap.Hutao.Extended.Service.User;

namespace Snap.Hutao.Extended.ViewModel.AvatarProperty;

[Service(ServiceLifetime.Scoped)]
public sealed partial class AvatarPropertyViewModelScopeContext
{
    [GeneratedConstructor]
    public partial AvatarPropertyViewModelScopeContext(IServiceProvider serviceProvider);

    public partial IContentDialogFactory ContentDialogFactory { get; }

    public partial IServiceScopeFactory ServiceScopeFactory { get; }

    public partial ICultivationService CultivationService { get; }

    public partial IAvatarInfoService AvatarInfoService { get; }

    public partial IBackpackService BackpackService { get; }

    public partial IClipboardProvider ClipboardProvider { get; }

    public partial IServiceProvider ServiceProvider { get; }

    public partial IMetadataService MetadataService { get; }

    public partial ITaskContext TaskContext { get; }

    public partial IUserService UserService { get; }

    public partial IMessenger Messenger { get; }
}