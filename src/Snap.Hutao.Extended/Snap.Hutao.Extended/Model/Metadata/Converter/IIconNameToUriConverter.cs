// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Extended.Model.Metadata.Converter;

public interface IIconNameToUriConverter
{
    static abstract Uri IconNameToUri(string name);
}