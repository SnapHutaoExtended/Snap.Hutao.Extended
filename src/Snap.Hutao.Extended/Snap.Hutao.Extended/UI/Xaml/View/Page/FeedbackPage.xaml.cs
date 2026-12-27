// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.UI.Xaml.Control;
using Snap.Hutao.Extended.ViewModel.Feedback;
using System.Runtime.CompilerServices;

namespace Snap.Hutao.Extended.UI.Xaml.View.Page;

public sealed partial class FeedbackPage : ScopedPage
{
    public FeedbackPage()
    {
        InitializeComponent();
    }

    protected override void LoadingOverride()
    {
        InitializeDataContext<FeedbackViewModel>();
    }

    public new FeedbackViewModel DataContext { get => Unsafe.As<FeedbackViewModel>(base.DataContext); set => base.DataContext = value; }
}
