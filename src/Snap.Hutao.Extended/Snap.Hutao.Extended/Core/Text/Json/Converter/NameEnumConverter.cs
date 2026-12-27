// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Text.Json.Annotation;

namespace Snap.Hutao.Extended.Core.Text.Json.Converter;

public sealed class NameEnumConverter<TEnum>() : UnsafeEnumConverter<TEnum>(JsonEnumHandling.String, JsonEnumHandling.String)
    where TEnum : struct, Enum;
