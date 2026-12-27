// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Snap.Hutao.Extended.Service.GachaLog;

namespace Snap.Hutao.Extended.ViewModel.GachaLog;

[BindableCustomPropertyProvider]
[Service(ServiceLifetime.Scoped)]
public sealed partial class HutaoCloudStatisticsViewModel : Abstraction.ViewModelSlim
{
    private readonly IGachaLogHutaoCloudService hutaoCloudService;
    private readonly ITaskContext taskContext;

    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial HutaoCloudStatisticsViewModel(IServiceProvider serviceProvider);

    [ObservableProperty]
    public partial HutaoStatistics? Statistics { get; set; }

    [ObservableProperty]
    public partial string? StatusMessage { get; set; }

    protected override async Task LoadAsync()
    {
        await taskContext.SwitchToMainThreadAsync();
        IsInitialized = false;
        StatusMessage = null;
        await taskContext.SwitchToBackgroundAsync();
        try
        {
            (bool isOk, HutaoStatistics statistics) = await hutaoCloudService.GetCurrentEventStatisticsAsync().ConfigureAwait(false);

            await taskContext.SwitchToMainThreadAsync();
            Statistics = isOk ? statistics : null;
            StatusMessage = Statistics switch
            {
                null => SH.ViewPageGachaLogGlobalLoadFailed,
                { HasSamples: false } => SH.ViewPageGachaLogGlobalNoSamples,
                _ => null,
            };
            IsInitialized = true;
        }
        catch (ObjectDisposedException)
        {
            // Ignore
            // Parent view model has been disposed
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or OperationCanceledException or System.Text.Json.JsonException)
        {
            await taskContext.SwitchToMainThreadAsync();
            Statistics = null;
            StatusMessage = SH.ViewPageGachaLogGlobalLoadFailed;
            IsInitialized = true;
        }
    }
}