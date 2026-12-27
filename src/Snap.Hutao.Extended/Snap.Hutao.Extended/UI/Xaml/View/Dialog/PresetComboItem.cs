// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;

namespace Snap.Hutao.Extended.UI.Xaml.View.Dialog;

[WinRT.GeneratedBindableCustomProperty([nameof(DisplayName)], [])]
public sealed partial class PresetComboItem
{
    public string DisplayName { get; set; } = string.Empty;
    public ReliquaryScoreConfigPreset? PresetKey { get; set; }
    public Guid? ConfigId { get; set; }
}
