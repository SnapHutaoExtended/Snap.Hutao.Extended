// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Service.Backpack;
using Snap.Hutao.Extended.Service.Metadata;
using Snap.Hutao.Extended.Service.Yae;

namespace Snap.Hutao.Extended.ViewModel.Backpack;

[Service(ServiceLifetime.Scoped)]
public sealed partial class BackpackViewModelScopeContext
{
    [GeneratedConstructor]
    public partial BackpackViewModelScopeContext(IServiceProvider serviceProvider);

    public partial IBackpackService BackpackService { get; }

    public partial IContentDialogFactory ContentDialogFactory { get; }

    public partial IMessenger Messenger { get; }

    public partial IMetadataService MetadataService { get; }

    public partial IServiceProvider ServiceProvider { get; }

    public partial ITaskContext TaskContext { get; }

    public partial IYaeService YaeService { get; }
}
