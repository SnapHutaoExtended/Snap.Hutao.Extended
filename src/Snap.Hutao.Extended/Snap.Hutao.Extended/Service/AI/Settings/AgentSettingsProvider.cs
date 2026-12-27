// Copyright (c) Snap Hutao RP. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.AI.Text.Json;

namespace Snap.Hutao.Extended.Service.AI.Settings;

[Service(ServiceLifetime.Singleton, typeof(ISettingsProvider<AgentSettings>))]
internal sealed partial class AgentSettingsProvider(IServiceProvider serviceProvider)
    : JsonSettingsProvider<AgentSettings>("agent-settings", serviceProvider.GetRequiredKeyedService<JsonSerializerOptions>(JsonSerializerOptionsKey.Settings));
