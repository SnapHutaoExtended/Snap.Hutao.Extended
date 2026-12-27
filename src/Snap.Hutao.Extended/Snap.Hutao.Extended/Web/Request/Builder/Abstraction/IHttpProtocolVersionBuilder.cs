// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Abstraction;

namespace Snap.Hutao.Extended.Web.Request.Builder.Abstraction;

public interface IHttpProtocolVersionBuilder : IBuilder
{
    Version Version { get; set; }
}