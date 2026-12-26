// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

global using Snap.Hutao.Remastered.Extension;
using Snap.Hutao.Remastered.Model.Intrinsic;
using Snap.Hutao.Remastered.Service.Yae.PlayerStore;
using System.Collections.Immutable;

// The portable tests source-link the two production parsers. They do not need the
// database navigation properties, UI-specific exporter labels, or the separate UIIF exporter.
namespace Snap.Hutao.Remastered.Model.Entity
{
    public sealed class BackpackArchive;

    public sealed record Achievement(uint Id, uint Current, AchievementStatus Status, DateTimeOffset Time);
}

namespace Snap.Hutao.Remastered.Model.InterChange.Achievement
{
    public sealed class UIAFInfo
    {
        public string UIAFVersion => UIAF.CurrentVersion;
        public static UIAFInfo CreateForEmbeddedYae() => new();
    }
}

namespace Snap.Hutao.Remastered.Model.InterChange.Inventory
{
    public sealed class UIIF
    {
        public required UIIFInfo Info { get; init; }
        public ImmutableArray<UIIFItem> List { get; init; }
    }

    public sealed class UIIFInfo
    {
        public static UIIFInfo CreateForEmbeddedYae() => throw new NotSupportedException();
    }

    public sealed class UIIFItem
    {
        public static UIIFItem FromInGameItem(Item item) => throw new NotSupportedException();
    }
}

namespace Snap.Hutao.Remastered.Core.Text.Json
{
    internal static class JsonOptions
    {
        public static JsonSerializerOptions CreateCompact() => new() { TypeInfoResolver = YaeTestJsonContext.Default };
    }

    [JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
    [JsonSerializable(typeof(Service.Yae.Achievement.AchievementFieldId))]
    [JsonSerializable(typeof(uint[]))]
    internal sealed partial class YaeTestJsonContext : JsonSerializerContext;
}
