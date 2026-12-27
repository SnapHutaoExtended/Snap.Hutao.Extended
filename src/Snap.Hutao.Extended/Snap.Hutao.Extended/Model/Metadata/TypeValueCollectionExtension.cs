// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Model.Intrinsic;
using Snap.Hutao.Extended.ViewModel.Wiki;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Model.Metadata;

public static class TypeValueCollectionExtension
{
    extension(TypeValueCollection<FightProperty, GrowCurveType> collection)
    {
        public ImmutableArray<PropertyCurveValue> ToPropertyCurveValues(BaseValue baseValue)
        {
            return collection.Array.SelectAsArray(static (info, baseValue) => new PropertyCurveValue(info.Type, info.Value, baseValue), baseValue);
        }
    }
}