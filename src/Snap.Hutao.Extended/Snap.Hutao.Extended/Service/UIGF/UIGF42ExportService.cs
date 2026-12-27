// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core;
using Snap.Hutao.Extended.Core.Text.Json;
using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Model.InterChange.GachaLog;
using Snap.Hutao.Extended.Model.Metadata.Item;
using Snap.Hutao.Extended.Service.GachaLog;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using System.Collections.Immutable;
using System.IO;

namespace Snap.Hutao.Extended.Service.UIGF;

[Service(ServiceLifetime.Transient, typeof(IUIGFExportService), Key = UIGFVersion.UIGF42)]
public sealed partial class UIGF42ExportService : AbstractUIGF40ExportService
{
    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial UIGF42ExportService(IServiceProvider serviceProvider);

    protected override string Version { get; } = "v4.2";

    public override async ValueTask ExportAsync(UIGFExportOptions exportOptions, CancellationToken token = default)
    {
        await taskContext.SwitchToBackgroundAsync();

        GachaLogServiceMetadataContext metadataContext = await metadataService.GetContextAsync<GachaLogServiceMetadataContext>(token).ConfigureAwait(false);

        Model.InterChange.GachaLog.UIGF42 uigf = new()
        {
            Info = new()
            {
                ExportApp = "Snap.Hutao.Extended",
                ExportAppVersion = $"{HutaoRuntime.Version}",
                ExportTimestamp = DateTimeOffset.Now.ToUnixTimeSeconds(),
                Version = Version,
            },
        };

        ExportGachaArchives(uigf, exportOptions.GachaArchiveUids, metadataContext);

        using (FileStream stream = File.Create(exportOptions.FilePath))
        {
            await JsonSerialize.SerializeAsync(stream, uigf, jsonOptions, token).ConfigureAwait(false);
        }
    }

    private void ExportGachaArchives(Model.InterChange.GachaLog.UIGF42 uigf, ImmutableArray<uint> uids, GachaLogServiceMetadataContext metadataContext)
    {
        base.ExportGachaArchives(uigf, uids, metadataContext);
        if (uids.Length <= 0)
        {
            return;
        }

        IGachaLogRepository gachaLogRepository = serviceProvider.GetRequiredService<IGachaLogRepository>();

        ImmutableArray<UIGFEntry<Hk4eUGCItem>>.Builder hk4eUgcResults = ImmutableArray.CreateBuilder<UIGFEntry<Hk4eUGCItem>>(uids.Length);

        foreach (ref readonly uint uid in uids.AsSpan())
        {
            GachaArchive? archive = gachaLogRepository.GetGachaArchiveByUid($"{uid}");
            ArgumentNullException.ThrowIfNull(archive);

            // Export beyond gacha (UGC) items
            ImmutableArray<BeyondGachaItem> beyondDbItems = gachaLogRepository.GetBeyondGachaItemImmutableArrayByArchiveId(archive.InnerId);
            int timezone = InferRegionTimeZone(uid);

            if (beyondDbItems.Length > 0)
            {
                UIGFEntry<Hk4eUGCItem> hk4eUgcEntry = new()
                {
                    Uid = uid,
                    TimeZone = timezone,
                    List = beyondDbItems.SelectAsArray(item =>
                    {
                        BydMaterial bydMaterial = metadataContext.GetBydMaterial(item.ItemId);
                        return Hk4eUGCItem.From(item, bydMaterial.Name, bydMaterial.TypeDescription ?? string.Empty, ((int)bydMaterial.RankLevel).ToString(), timezone);
                    }),
                };
                hk4eUgcResults.Add(hk4eUgcEntry);
            }
        }

        uigf.Hk4eUgc = hk4eUgcResults.ToImmutable();
    }
}
