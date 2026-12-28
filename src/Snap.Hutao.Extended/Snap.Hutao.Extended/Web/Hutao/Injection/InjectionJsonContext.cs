// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using System.Text.Json.Serialization;

namespace Snap.Hutao.Extended.Web.Hutao.Injection;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(InjectionStatusResponse))]
internal sealed partial class InjectionJsonContext : JsonSerializerContext
{
}
