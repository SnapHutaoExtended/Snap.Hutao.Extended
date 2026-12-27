// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Property;
using Snap.Hutao.Extended.Core.Setting;
using Snap.Hutao.Extended.Model;
using Snap.Hutao.Extended.Service.Abstraction;
using System.Collections.Immutable;
using System.Globalization;

namespace Snap.Hutao.Extended.Service;

[Service(ServiceLifetime.Singleton)]
public sealed partial class CultureOptions : DbStoreOptions
{
    [GeneratedConstructor(CallBaseConstructor = true)]
    public partial CultureOptions(IServiceProvider serviceProvider);

    public static ImmutableArray<NameCultureInfoValue> Cultures { get; } = SupportedCultures.GetValues();

    public ImmutableArray<NameValue<DayOfWeek>> DayOfWeeks { get => !field.IsDefaultOrEmpty ? field : field = ImmutableCollectionsNameValue.FromEnum<DayOfWeek>(CurrentCulture.Value.DateTimeFormat.GetDayName); }

    public CultureInfo SystemCulture { get; set; } = default!;

    public string LocaleName { get => LocaleNames.GetLocaleName(CurrentCulture.Value); }

    [field: AllowNull]
    [field: MaybeNull]
    public string LanguageCode
    {
        get
        {
            if (field is null && !LocaleNames.TryGetLanguageCodeFromLocaleName(LocaleName, out field))
            {
                throw new KeyNotFoundException($"Invalid localeName: '{LocaleName}'");
            }

            return field;
        }
    }

    [field: MaybeNull]
    public IObservableProperty<DayOfWeek> FirstDayOfWeek { get => field ??= CreateProperty(SettingKeys.FirstDayOfWeek, CurrentCulture.Value.DateTimeFormat.FirstDayOfWeek); }
}
