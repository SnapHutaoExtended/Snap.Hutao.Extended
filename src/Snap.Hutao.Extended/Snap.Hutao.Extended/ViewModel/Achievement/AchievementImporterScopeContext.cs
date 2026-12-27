// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DataTransfer;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Factory.Picker;
using Snap.Hutao.Extended.Service.Yae;

namespace Snap.Hutao.Extended.ViewModel.Achievement;

[Service(ServiceLifetime.Scoped)]
public sealed partial class AchievementImporterScopeContext
{
    [GeneratedConstructor]
    public partial AchievementImporterScopeContext(IServiceProvider serviceProvider);

    public partial IFileSystemPickerInteraction FileSystemPickerInteraction { get; }

    public partial JsonSerializerOptions JsonSerializerOptions { get; }

    public partial IContentDialogFactory ContentDialogFactory { get; }

    public partial IClipboardProvider ClipboardProvider { get; }

    public partial IServiceProvider ServiceProvider { get; }

    public partial IYaeService YaeService { get; }

    public partial IMessenger Messenger { get; }
}