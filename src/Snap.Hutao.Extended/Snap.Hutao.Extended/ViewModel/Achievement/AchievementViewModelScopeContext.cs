// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DataTransfer;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Factory.Picker;
using Snap.Hutao.Extended.Service.Achievement;
using Snap.Hutao.Extended.Service.Metadata;

namespace Snap.Hutao.Extended.ViewModel.Achievement;

[Service(ServiceLifetime.Scoped)]
public sealed partial class AchievementViewModelScopeContext
{
    [GeneratedConstructor]
    public partial AchievementViewModelScopeContext(IServiceProvider serviceProvider);

    public partial IFileSystemPickerInteraction FileSystemPickerInteraction { get; }

    public partial ILogger<AchievementViewModelScopeContext> Logger { get; }

    public partial JsonSerializerOptions JsonSerializerOptions { get; }

    public partial IContentDialogFactory ContentDialogFactory { get; }

    public partial AchievementImporter AchievementImporter { get; }

    public partial IAchievementService AchievementService { get; }

    public partial IClipboardProvider ClipboardProvider { get; }

    public partial IServiceProvider ServiceProvider { get; }

    public partial IMetadataService MetadataService { get; }

    public partial ITaskContext TaskContext { get; }

    public partial IMessenger Messenger { get; }
}