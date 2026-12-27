// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Web.WebView2.Core;
using Snap.Hutao.Extended.ViewModel.User;
using Snap.Hutao.Extended.Web.Bridge;

namespace Snap.Hutao.Extended.UI.Xaml.View.Window.WebView2;

public interface IJSBridgeUriSourceProvider
{
    MiHoYoJSBridge CreateJSBridge(IServiceProvider serviceProvider, CoreWebView2 coreWebView2, UserAndUid userAndUid);

    string? GetSource(UserAndUid userAndUid);
}