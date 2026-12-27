// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Web.WebView2.Core;
using Snap.Hutao.Extended.UI.Xaml.View.Window.WebView2;
using Snap.Hutao.Extended.ViewModel.User;
using Snap.Hutao.Extended.Web.Bridge;
using Snap.Hutao.Extended.Web.Hoyolab;

namespace Snap.Hutao.Extended.ViewModel.DailyNote;

public sealed class DailyJSBridgeUriSourceProvider : IJSBridgeUriSourceProvider
{
    public MiHoYoJSBridge CreateJSBridge(IServiceProvider serviceProvider, CoreWebView2 coreWebView2, UserAndUid userAndUid)
    {
        return ActivatorUtilities.CreateInstance<MiHoYoJSBridge>(serviceProvider, coreWebView2, userAndUid);
    }

    public string GetSource(UserAndUid userAndUid)
    {
        string query = userAndUid.Uid.ToRoleIdServerQueryString();
        return $"https://webstatic.mihoyo.com/app/community-game-records/index.html?bbs_presentation_style=fullscreen#/ys/daily/?{query}";
    }
}