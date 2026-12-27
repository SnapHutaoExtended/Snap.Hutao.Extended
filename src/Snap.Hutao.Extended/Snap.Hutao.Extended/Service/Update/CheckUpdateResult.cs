// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Web.Hutao;

namespace Snap.Hutao.Extended.Service.Update;

public sealed class CheckUpdateResult
{
    public CheckUpdateResultKind Kind { get; set; }

    public HutaoPackageInformation? PackageInformation { get; set; }
}
