// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Extended.Service.Notification;
using Snap.Hutao.Extended.Service.User;
using Snap.Hutao.Extended.Web.Hoyolab.Takumi.GameRecord.HardChallenge;
using Snap.Hutao.Extended.Web.Hutao.HardChallenge;
using Snap.Hutao.Extended.Web.Hutao.Response;
using System.Collections.Immutable;
using System.Net.Http;
using RatedAvatar = Snap.Hutao.Extended.ViewModel.Complex.AvatarView;

namespace Snap.Hutao.Extended.ViewModel.HardChallenge;

public sealed partial class HardChallengeViewModel
{
    private ChallengeStatistics? currentStatistics;
    private ChallengeStatistics? previousStatistics;
    private HardChallengeMetadataContext? statisticsMetadata;
    private uint displayedSchedule;

    [ObservableProperty]
    public partial bool CloudPrevious { get; set; }

    [ObservableProperty]
    public partial bool CloudMultiplayer { get; set; }

    [ObservableProperty]
    public partial bool IsCloudBusy { get; set; }

    [ObservableProperty]
    public partial string? CloudStatus { get; set; }

    [ObservableProperty]
    public partial string CloudPeriod { get; set; } = string.Empty;

    [ObservableProperty]
    public partial int CloudSampleCount { get; set; }

    [ObservableProperty]
    public partial ImmutableArray<ChallengeDifficultyView> CloudDifficulties { get; set; } = [];

    [ObservableProperty]
    public partial ImmutableArray<RatedAvatar> CloudAvatars { get; set; } = [];

    partial void OnCloudPreviousChanged(bool value)
    {
        ShowCloudStatistics();
    }

    partial void OnCloudMultiplayerChanged(bool value)
    {
        ShowCloudStatistics();
    }

    [Command("LoadCloudStatisticsCommand")]
    private async Task LoadCloudStatisticsAsync()
    {
        await taskContext.SwitchToMainThreadAsync();
        if (IsCloudBusy)
        {
            return;
        }

        IsCloudBusy = true;
        try
        {
            await taskContext.SwitchToBackgroundAsync();
            if (!await metadataService.InitializeAsync().ConfigureAwait(false))
            {
                await taskContext.SwitchToMainThreadAsync();
                CloudStatus = SH.ViewPageCloudStatisticsUnavailable;
                return;
            }

            HardChallengeMetadataContext metadata = await metadataService.GetContextAsync<HardChallengeMetadataContext>(CancellationToken).ConfigureAwait(false);
            using IServiceScope scope = serviceProvider.CreateScope();
            HutaoHardChallengeClient client = scope.ServiceProvider.GetRequiredService<HutaoHardChallengeClient>();
            Task<ChallengeStatistics?> current = ReadAsync(client, false);
            Task<ChallengeStatistics?> previous = ReadAsync(client, true);
            await Task.WhenAll(current, previous).ConfigureAwait(false);

            await taskContext.SwitchToMainThreadAsync();
            statisticsMetadata = metadata;
            currentStatistics = await current;
            previousStatistics = await previous;
            ShowCloudStatistics();
        }
        finally
        {
            await taskContext.SwitchToMainThreadAsync();
            IsCloudBusy = false;
        }

        async Task<ChallengeStatistics?> ReadAsync(HutaoHardChallengeClient client, bool last)
        {
            try
            {
                HutaoResponse<ChallengeStatistics> response = await client.GetStatisticsAsync(last, CancellationToken).ConfigureAwait(false);
                return response.ReturnCode == 0 ? response.Data : null;
            }
            catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
            {
                return null;
            }
        }
    }

    [Command("SubmitCloudStatisticsCommand")]
    private async Task SubmitCloudStatisticsAsync()
    {
        await taskContext.SwitchToMainThreadAsync();
        uint schedule = displayedSchedule;
        if (schedule == 0 || IsCloudBusy)
        {
            return;
        }

        Model.Entity.HardChallengeEntry? entry = HardChallengeEntries?.Source.FirstOrDefault(view => view.ScheduleId == schedule)?.Entity;
        if (entry is null)
        {
            messenger.Send(InfoBarMessage.Warning(SH.ViewPageHardChallengeNoResults));
            return;
        }

        string title = CloudPeriod;
        User.UserAndUid? user = await userService.GetCurrentUserAndUidAsync().ConfigureAwait(false);
        if (user is null || user.Uid.Value != entry.Uid)
        {
            messenger.Send(InfoBarMessage.Warning(SH.MustSelectUserAndUid));
            return;
        }

        ChallengeSubmission submission = new()
        {
            ScheduleId = schedule,
            Uid = entry.Uid,
            SinglePlayer = GetResult(entry.HardChallengeData.SinglePlayer),
            MultiPlayer = GetResult(entry.HardChallengeData.MultiPlayer),
        };

        if (submission.SinglePlayer is null && submission.MultiPlayer is null)
        {
            messenger.Send(InfoBarMessage.Warning(SH.ViewPageHardChallengeNoResults));
            return;
        }

        await taskContext.SwitchToMainThreadAsync();
        if (displayedSchedule != schedule || await contentDialogFactory.CreateForConfirmCancelAsync(title, SH.ViewPageHardChallengeUploadNotice) != ContentDialogResult.Primary)
        {
            return;
        }

        using IServiceScope scope = serviceProvider.CreateScope();
        HutaoHardChallengeClient client = scope.ServiceProvider.GetRequiredService<HutaoHardChallengeClient>();
        HutaoResponse response = await client.UploadAsync(submission, CancellationToken).ConfigureAwait(false);
        if (response.ReturnCode == 0)
        {
            messenger.Send(InfoBarMessage.Success(SH.ViewPageHardChallengeUploaded));
            await LoadCloudStatisticsAsync().ConfigureAwait(false);
        }
        else
        {
            messenger.Send(InfoBarMessage.Warning(response.GetLocalizationMessageOrMessage()));
        }

        static ChallengeEntry? GetResult(HardChallengeDataEntry? source)
        {
            if (source is not { HasData: true, Best: { Seconds: > 0 } best } || source.Challenges.IsDefaultOrEmpty)
            {
                return null;
            }

            uint[] avatars = [.. source.Challenges.Where(round => !round.Team.IsDefaultOrEmpty)
                .SelectMany(round => round.Team).Select(avatar => avatar.AvatarId.Value).Distinct()];
            return avatars.Length == 0 ? null : new() { Difficulty = (int)best.Difficulty, Seconds = best.Seconds, AvatarIds = avatars };
        }
    }

    private void ShowCloudStatistics()
    {
        ChallengeStatistics? statistics = CloudPrevious ? previousStatistics : currentStatistics;
        ChallengeMode? mode = CloudMultiplayer ? statistics?.MultiPlayer : statistics?.SinglePlayer;
        displayedSchedule = statistics?.ScheduleId ?? 0;
        CloudSampleCount = mode?.PlayerCount ?? 0;
        CloudPeriod = string.Empty;
        CloudDifficulties = [];
        CloudAvatars = [];
        if (mode is null || statisticsMetadata is not { } context)
        {
            CloudStatus = SH.ViewPageCloudStatisticsUnavailable;
            return;
        }

        CloudPeriod = context.IdHardChallengeScheduleMap.TryGetValue((HardChallengeScheduleId)displayedSchedule, out Model.Metadata.HardChallengeSchedule? schedule)
            ? schedule.Name : displayedSchedule.ToString(System.Globalization.CultureInfo.CurrentCulture);
        CloudStatus = mode.PlayerCount == 0 ? SH.ViewPageCloudStatisticsNoSamples : null;
        CloudDifficulties = [.. mode.Difficulties.Select(row => new ChallengeDifficultyView(row))];
        CloudAvatars = [.. mode.AvatarRates.Where(rate => context.IdAvatarMap.ContainsKey((AvatarId)rate.Item))
            .Select(rate => new RatedAvatar(context.IdAvatarMap[(AvatarId)rate.Item], rate.Rate))];
    }
}
