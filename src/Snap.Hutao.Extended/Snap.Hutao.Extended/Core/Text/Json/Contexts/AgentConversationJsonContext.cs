// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.AI.Compatibility.OpenAIChatCompletion;
using Snap.Hutao.Extended.Service.AI.Models;

namespace Snap.Hutao.Extended.Core.Text.Json;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(AgentConversation))]
[JsonSerializable(typeof(RoundTripInMemoryChatHistoryProvider.State))]
internal sealed partial class AgentConversationJsonContext : JsonSerializerContext;
