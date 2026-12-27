// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.Model.Metadata.Converter;
using Snap.Hutao.Extended.Model.Metadata.Weapon;

namespace Snap.Hutao.Extended.ViewModel.Complex;

public sealed partial class WeaponView : CollocationView
{
    public WeaponView(Weapon weapon, double rate, double? lastRate)
        : base(rate, lastRate)
    {
        Name = weapon.Name;
        Icon = EquipIconConverter.IconNameToUri(weapon.Icon);
        Quality = weapon.Quality;
    }

    public override string Name { get; }

    public override Uri Icon { get; }

    public override QualityType Quality { get; }
}