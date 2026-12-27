// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Model.InterChange.Achievement;
using Snap.Hutao.Extended.Service.Achievement;

namespace Snap.Hutao.Extended.UI.Xaml.View.Dialog;

[DependencyProperty<UIAF>("UIAF")]
public sealed partial class AchievementImportDialog : ContentDialog
{
    private readonly IContentDialogFactory contentDialogFactory;

    public AchievementImportDialog(IServiceProvider serviceProvider, UIAF uiaf)
    {
        InitializeComponent();

        contentDialogFactory = serviceProvider.GetRequiredService<IContentDialogFactory>();
        UIAF = uiaf;
    }

    public async ValueTask<ValueResult<bool, ImportStrategyKind>> GetImportStrategyAsync()
    {
        ContentDialogResult result = await contentDialogFactory.EnqueueAndShowAsync(this).ShowTask.ConfigureAwait(false);
        await contentDialogFactory.TaskContext.SwitchToMainThreadAsync();
        return new(result is ContentDialogResult.Primary, (ImportStrategyKind)ImportModeSelector.SelectedIndex);
    }
}