// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Factory.ContentDialog;
using Snap.Hutao.Extended.Model.Entity;
using Snap.Hutao.Extended.Service.Game.Package;
using Snap.Hutao.Extended.Service.Game.Scheme;

namespace Snap.Hutao.Extended.ViewModel.Game;

public interface IViewModelSupportLaunchExecution
{
    LaunchScheme? TargetScheme { get; }

    LaunchScheme? CurrentScheme { get; }

    GameAccount? GameAccount { get; }

    ValueTask<BlockDeferral<PackageConvertStatus>> CreateConvertBlockDeferralAsync();
}