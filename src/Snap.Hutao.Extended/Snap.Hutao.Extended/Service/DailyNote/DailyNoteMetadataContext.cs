// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Metadata;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableArray;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.DailyNote;

public class DailyNoteMetadataContext : IMetadataContext,
    IMetadataArrayChapterSource
{
    public ImmutableArray<Chapter> Chapters { get; set; } = default!;
}
