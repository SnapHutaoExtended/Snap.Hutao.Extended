// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.ExceptionService;
using Snap.Hutao.Extended.Model;
using Snap.Hutao.Extended.Model.Metadata;
using Snap.Hutao.Extended.Model.Metadata.Abstraction;
using Snap.Hutao.Extended.Model.Metadata.Avatar;
using Snap.Hutao.Extended.Model.Metadata.Item;
using Snap.Hutao.Extended.Model.Metadata.Weapon;
using Snap.Hutao.Extended.Model.Primitive;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableArray;
using Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableDictionary;
using Snap.Hutao.Extended.Web.Hoyolab.Hk4e.Event.GachaInfo;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.GachaLog;

public sealed class GachaLogServiceMetadataContext : IMetadataContext,
    IMetadataArrayGachaEventSource,
    IMetadataDictionaryIdAvatarSource,
    IMetadataDictionaryIdWeaponSource,
    IMetadataDictionaryNameAvatarSource,
    IMetadataDictionaryNameWeaponSource,
    IMetadataDictionaryIdBydMaterialSource
{
    public ImmutableArray<GachaEvent> GachaEvents { get; set; } = default!;

    public ImmutableDictionary<AvatarId, Avatar> IdAvatarMap { get; set; } = default!;

    public ImmutableDictionary<WeaponId, Weapon> IdWeaponMap { get; set; } = default!;

    public ImmutableDictionary<string, Avatar> NameAvatarMap { get; set; } = default!;

    public ImmutableDictionary<string, Weapon> NameWeaponMap { get; set; } = default!;
    public ImmutableDictionary<BydMaterialId, BydMaterial> IdBydMaterialMap { get; set; } = default!;

    public Item GetItemByNameAndType(string name, string type)
    {
        if (string.Equals(type, SH.ModelInterchangeUIGFItemTypeAvatar, StringComparison.Ordinal))
        {
            if (NameAvatarMap.TryGetValue(name, out Avatar? avatar))
            {
                return avatar.GetOrCreateItem();
            }

            throw HutaoException.Throw(SH.FormatServiceGachaLogItemMetadataNotFound(name));
        }

        if (string.Equals(type, SH.ModelInterchangeUIGFItemTypeWeapon, StringComparison.Ordinal))
        {
            if (NameWeaponMap.TryGetValue(name, out Weapon? weapon))
            {
                return weapon.GetOrCreateItem();
            }

            throw HutaoException.Throw(SH.FormatServiceGachaLogItemMetadataNotFound(name));
        }

        throw HutaoException.NotSupported($"Unsupported item type and name: '{type},{name}'");
    }

    public uint GetItemId(GachaLogItem item)
    {
        return GetItemByNameAndType(item.Name, item.ItemType).Id;
    }

    public INameQualityAccess GetNameQualityByItemId(uint id)
    {
        uint place = id.StringLength;
        return place switch
        {
            8U => IdAvatarMap[id],
            5U => IdWeaponMap[id],
            _ => throw HutaoException.NotSupported($"Id places: {place}"),
        };
    }
}
