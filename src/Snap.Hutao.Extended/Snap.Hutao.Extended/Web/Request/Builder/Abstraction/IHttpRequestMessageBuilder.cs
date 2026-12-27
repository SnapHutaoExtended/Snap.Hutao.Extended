// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Abstraction;
using System.Net.Http;

namespace Snap.Hutao.Extended.Web.Request.Builder.Abstraction;

public interface IHttpRequestMessageBuilder : IBuilder
{
    HttpRequestMessage HttpRequestMessage { get; set; }
}