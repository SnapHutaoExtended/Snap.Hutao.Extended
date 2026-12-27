// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Text.Json;
using Snap.Hutao.Extended.Web.Hutao.HutaoAsAService;
using Snap.Hutao.Extended.Web.Hutao.Response;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Web.Hutao;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(HutaoResponse<ImmutableArray<GitRepository>>), TypeInfoPropertyName = "GitRepositoriesResponse")]
[JsonSerializable(typeof(HutaoResponse<ImmutableArray<Announcement>>), TypeInfoPropertyName = "AnnouncementListResponse")]
internal sealed partial class InfrastructureJsonContext : JsonSerializerContext
{
    public static InfrastructureJsonContext Wire { get; } = new(JsonWireOptions.Create());
}
