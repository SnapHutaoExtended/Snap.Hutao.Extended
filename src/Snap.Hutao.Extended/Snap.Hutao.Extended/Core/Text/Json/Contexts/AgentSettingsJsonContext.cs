// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Extensions.AI;
using Snap.Hutao.Extended.Service.AI.Models;
using Snap.Hutao.Extended.Service.AI.Settings;

namespace Snap.Hutao.Extended.Core.Text.Json;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(AgentSettings))]
[JsonSerializable(typeof(ModelProviderType))]
[JsonSerializable(typeof(ReasoningEffort))]
internal sealed partial class AgentSettingsJsonContext : JsonSerializerContext;
