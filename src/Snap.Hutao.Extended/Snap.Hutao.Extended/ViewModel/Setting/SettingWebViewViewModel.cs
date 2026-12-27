// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model;
using Snap.Hutao.Extended.Service;
using Snap.Hutao.Extended.Web.Bridge;

namespace Snap.Hutao.Extended.ViewModel.Setting;

[BindableCustomPropertyProvider]
[Service(ServiceLifetime.Scoped)]
public sealed partial class SettingWebViewViewModel : Abstraction.ViewModel
{
    [GeneratedConstructor]
    public partial SettingWebViewViewModel(IServiceProvider serviceProvider);

    public partial AppOptions AppOptions { get; }

    // TODO: Replace with IObservableProperty
    public NameValue<BridgeShareSaveType>? SelectedShareSaveType
    {
        get => field ??= AppOptions.BridgeShareSaveTypes.Single(t => t.Value == AppOptions.BridgeShareSaveType.Value);
        set
        {
            if (SetProperty(ref field, value) && value is not null)
            {
                AppOptions.BridgeShareSaveType.Value = value.Value;
            }
        }
    }

}