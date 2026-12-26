// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Web.Endpoint.Hutao;

public interface IInfrastructureGitRepositoryEndpoints : IInfrastructureRootAccess
{
    string AllGitRepositories() => PublicContent.RepositoryCatalog;
}
