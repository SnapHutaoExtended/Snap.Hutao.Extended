// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;

namespace Snap.Hutao.Extended.Model.Metadata.Abstraction;

public interface INameQualityAccess : INameAccess
{
    QualityType Quality { get; }
}