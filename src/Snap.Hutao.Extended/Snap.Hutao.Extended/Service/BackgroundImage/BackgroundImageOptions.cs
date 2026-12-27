// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Snap.Hutao.Extended.Web.Hutao.Wallpaper;

namespace Snap.Hutao.Extended.Service.BackgroundImage;

[Service(ServiceLifetime.Singleton)]
public sealed partial class BackgroundImageOptions : ObservableObject
{
    [ObservableProperty]
    public partial Wallpaper? Wallpaper { get; set; }
}