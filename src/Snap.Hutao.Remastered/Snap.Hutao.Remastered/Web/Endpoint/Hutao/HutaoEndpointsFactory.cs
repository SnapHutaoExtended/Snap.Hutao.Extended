// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Web.Endpoint.Hutao;

[Service(ServiceLifetime.Singleton, typeof(IHutaoEndpointsFactory))]
public sealed partial class HutaoEndpointsFactory : IHutaoEndpointsFactory
{
    private readonly IServiceProvider serviceProvider;

    [GeneratedConstructor]
    public partial HutaoEndpointsFactory(IServiceProvider serviceProvider);

    public IHutaoEndpoints Create()
    {
        return serviceProvider.GetRequiredKeyedService<IHutaoEndpoints>(HutaoEndpointsKind.Release);
    }
}