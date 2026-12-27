// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Snap.Hutao.Extended.Core.Text.Json;

namespace Snap.Hutao.Extended.Model.Entity.Configuration;

public sealed class JsonTextValueConverter<TPropertyType> : ValueConverter<TPropertyType, string>
{
    [SuppressMessage("", "SH007")]
    public JsonTextValueConverter()
        : base(
            static obj => PersistenceJson.Serialize(obj),
            static str => string.IsNullOrEmpty(str) ? default! : PersistenceJson.Deserialize<TPropertyType>(str)!)
    {
    }
}
