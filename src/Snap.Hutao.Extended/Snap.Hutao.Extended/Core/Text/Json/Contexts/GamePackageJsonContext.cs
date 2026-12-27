// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Service.Game.Package;
using Snap.Hutao.Extended.Service.Game.Package.Advanced;
using Snap.Hutao.Extended.Web.Hoyolab.Downloader;
using Snap.Hutao.Extended.Web.Response;

namespace Snap.Hutao.Extended.Core.Text.Json;

[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(VersionItem))]
[JsonSerializable(typeof(PredownloadStatus))]
[JsonSerializable(typeof(Response<SophonBuild>))]
internal sealed partial class GamePackageJsonContext : JsonSerializerContext;
