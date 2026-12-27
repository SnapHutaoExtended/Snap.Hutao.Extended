// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.DependencyInjection.Abstraction;

namespace Snap.Hutao.Extended.Web.Hoyolab.Downloader;

[Service(ServiceLifetime.Transient, typeof(IOverseaSupportFactory<ISophonClient>))]
public sealed partial class SophonClientFactory : OverseaSupportFactory<ISophonClient, SophonClient, SophonClientOversea>
{
    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial SophonClientFactory(IServiceProvider serviceProvider);
}