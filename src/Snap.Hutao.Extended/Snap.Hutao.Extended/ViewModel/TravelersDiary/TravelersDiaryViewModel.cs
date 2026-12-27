// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Snap.Hutao.Extended.Core.DependencyInjection.Abstraction;
using Snap.Hutao.Extended.Service.Notification;
using Snap.Hutao.Extended.Service.User;
using Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord;
using Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.Ledger;
using Snap.Hutao.Extended.Web.Response;

namespace Snap.Hutao.Extended.ViewModel.TravelersDiary;

[BindableCustomPropertyProvider]
[Service(ServiceLifetime.Scoped)]
public sealed partial class TravelersDiaryViewModel : Abstraction.ViewModelSlim
{
    private readonly ITaskContext taskContext;
    private readonly IMessenger messenger;

    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial TravelersDiaryViewModel(IServiceProvider serviceProvider);

    // This property must be a reference type
    [ObservableProperty]
    public partial Ledger? Ledger { get; set; }

    /// <inheritdoc/>
    protected override async Task LoadAsync()
    {
        using (IServiceScope scope = ServiceProvider.CreateScope())
        {
            IUserService userService = scope.ServiceProvider.GetRequiredService<IUserService>();
            if (await userService.GetCurrentUserAndUidAsync().ConfigureAwait(false) is not { } userAndUid)
            {
                await taskContext.SwitchToMainThreadAsync();
                IsInitialized = true;
                return;
            }

            try
            {
                IGameRecordClient gameRecordClient = scope.ServiceProvider
                    .GetRequiredService<IOverseaSupportFactory<IGameRecordClient>>()
                    .CreateFor(userAndUid);

                Response<Ledger> response = await gameRecordClient.GetLedgerAsync(userAndUid, 0, CancellationToken.None).ConfigureAwait(false);
                if (ResponseValidator.TryValidateWithoutUINotification(response, out Ledger? ledger))
                {
                    await taskContext.SwitchToMainThreadAsync();
                    Ledger = ledger;
                    IsInitialized = true;
                }
            }
            catch (Exception ex)
            {
                messenger.Send(InfoBarMessage.Error(ex));
            }
        }
    }
}
