// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.AI.Migration;

namespace Snap.Hutao.Extended.Core.Text.Json;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(LegacyModelProfile))]
[JsonSerializable(typeof(LegacyConversation))]
[JsonSerializable(typeof(List<LegacyModelProfile>))]
[JsonSerializable(typeof(List<LegacyConversation>))]
internal sealed partial class AgentJsonContext : JsonSerializerContext;
