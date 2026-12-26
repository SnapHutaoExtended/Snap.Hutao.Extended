// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Web;

[Service(ServiceLifetime.Singleton, typeof(IServerDomainService))]
public sealed class ServerDomainService : IServerDomainService
{
    internal const string Origin = "https://hutao.dakang233.com";

    private static readonly Lazy<IServerDomainService> Shared = new(static () => Ioc.Default.GetRequiredService<IServerDomainService>());

    /// <summary>
    /// Gets the instance owned by the container.
    /// </summary>
    /// <remarks>
    /// Only for the consumers that cannot take constructor injection: XAML value converters (their instances
    /// and static field initializers are owned by the XAML parser) and the static system proxy singleton,
    /// which is created while the container is still being built. Everything else must inject
    /// <see cref="IServerDomainService"/>.
    /// </remarks>
    public static IServerDomainService Current
    {
        get => Shared.Value;
    }

    public string GetHomaRoot() => Origin;

    public string GetApiRoot() => Origin;

    public string GetRootDomain() => Origin;
}
