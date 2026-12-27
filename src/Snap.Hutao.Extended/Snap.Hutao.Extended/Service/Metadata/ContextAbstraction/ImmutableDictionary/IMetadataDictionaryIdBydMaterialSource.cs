using Snap.Hutao.Extended.Model.Metadata.Item;
using Snap.Hutao.Extended.Model.Primitive;
using System.Collections.Immutable;

namespace Snap.Hutao.Extended.Service.Metadata.ContextAbstraction.ImmutableDictionary;

public interface IMetadataDictionaryIdBydMaterialSource
{
    ImmutableDictionary<BydMaterialId, BydMaterial> IdBydMaterialMap { get; set; }
}
