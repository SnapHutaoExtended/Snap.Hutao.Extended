// Copyright (c) Snap Hutao RP. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Remastered.Web.Hutao;
using System.Collections.Immutable;

namespace Snap.Hutao.Remastered.Service.Git;

public static class BuiltInRepositoryCatalog
{
    // Snapshot supplied for emergency use only after the live catalogue fails.
    private const string Snapshot = """
        {"data":[
          {"Id":1,"name":"Snap.Metadata","friendly_name":"Snap.Hutao.Extended","https_url":"https://hutao.dakang233.com/_assets/git/Snap.Metadata.git","web_url":"https://hutao.dakang233.com/_assets/git/Snap.Metadata.git","type":"Public","CreatedAt":"2026-12-26T00:00:00Z","UpdatedAt":"2026-12-26T00:00:00Z"}
        ],"retcode":0,"code":0,"message":"OK"}
        """;

    public static ImmutableArray<GitRepository> Create()
    {
        return JsonSerializer.Deserialize(Snapshot, InfrastructureJsonContext.Wire.GitRepositoriesResponse)!.Data;
    }
}
