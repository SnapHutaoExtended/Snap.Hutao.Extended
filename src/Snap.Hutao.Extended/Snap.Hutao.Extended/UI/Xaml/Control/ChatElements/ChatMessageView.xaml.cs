// Copyright (c) 2026 DGP Studio. All rights reserved.
// Licensed under the MIT license.
// Adapted from Snap.Nicole.

using Microsoft.UI.Xaml.Controls;
using Snap.Hutao.Extended.Service.AI.Observables;

namespace Snap.Hutao.Extended.UI.Xaml.Control.ChatElements;

[DependencyProperty<ObservableChatMessage>("Message")]
internal sealed partial class ChatMessageView : UserControl
{
    public ChatMessageView()
    {
        InitializeComponent();
    }
}
