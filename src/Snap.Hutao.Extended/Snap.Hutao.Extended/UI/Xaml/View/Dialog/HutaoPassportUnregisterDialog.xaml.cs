// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Common;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.Core.Logging;
using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Service.Notification;
using Snap.Hutao.Extended.UI.Xaml.Control;
using Snap.Hutao.Extended.Web.Hutao;
using Snap.Hutao.Extended.Web.Hutao.Response;
using Snap.Hutao.Extended.Web.Response;
using WinUI.LiquidGlass;

namespace Snap.Hutao.Extended.UI.Xaml.View.Dialog;

[DependencyProperty<string>("UserName")]
[DependencyProperty<string>("Password")]
[DependencyProperty<string>("VerifyCode")]
public sealed partial class HutaoPassportUnregisterDialog : ContentDialog
{
    private readonly IContentDialogFactory contentDialogFactory;
    private readonly IServiceScopeFactory serviceScopeFactory;
    private readonly IMessenger messenger;

    [GeneratedConstructor(InitializeComponent = true)]
    public partial HutaoPassportUnregisterDialog(IServiceProvider serviceProvider);

    public async ValueTask<ValueResult<bool, (string? UserName, string? Passport, string? VerifyCode)>> GetInputAsync(string? userName)
    {
        InitializeUserNameTextBox(userName);
        PasswordRevealToggle.IsChecked = false;
        ContentDialogResult result = await contentDialogFactory.EnqueueAndShowAsync(this).ShowTask.ConfigureAwait(false);
        await contentDialogFactory.TaskContext.SwitchToMainThreadAsync();
        return new(result is ContentDialogResult.Primary, (UserName, Password, VerifyCode));
    }

    [Command("VerifyCommand")]
    private async Task VerifyAsync()
    {
        SentrySdk.AddBreadcrumb(BreadcrumbFactory.CreateUI("Verify", "HutaoPassportUnregisterDialog.Command"));

        if (string.IsNullOrEmpty(UserName))
        {
            return;
        }

        if (!UserName.IsEmail())
        {
            messenger.Send(InfoBarMessage.Warning(SH.ViewModelHutaoPassportEmailNotValidHint));
            return;
        }

        using (IServiceScope scope = serviceScopeFactory.CreateScope())
        {
            HutaoPassportClient hutaoPassportClient = scope.ServiceProvider.GetRequiredService<HutaoPassportClient>();

            HutaoResponse response = await hutaoPassportClient.RequestVerifyAsync(UserName, VerifyCodeRequestType.CancelRegistration).ConfigureAwait(false);
            if (!ResponseValidator.TryValidate(response, scope.ServiceProvider))
            {
                await contentDialogFactory.TaskContext.SwitchToMainThreadAsync();
                Hide();
                return;
            }

            messenger.Send(InfoBarMessage.Information(response.GetLocalizationMessage()));
        }
    }

    private void InitializeUserNameTextBox(string? userName)
    {
        if (string.IsNullOrEmpty(userName))
        {
            return;
        }

        UserName = userName;
        UserNameTextBox.IsEnabled = false;
    }

    private void OnPasswordRevealChanged(object sender, RoutedEventArgs args)
    {
        PasswordRevealHelper.Apply(PasswordRevealToggle, PasswordRevealIcon, NativePasswordBox, GlassPasswordBox);
    }

    private void OnGlassPasswordBoxLoaded(object sender, RoutedEventArgs args)
    {
        if (sender is LiquidGlassPasswordBox glassPasswordBox)
        {
            PasswordRevealHelper.Apply(glassPasswordBox, PasswordRevealToggle.IsChecked is true);
        }
    }
}