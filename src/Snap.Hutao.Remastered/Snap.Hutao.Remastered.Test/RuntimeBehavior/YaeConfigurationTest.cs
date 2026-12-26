// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Google.Protobuf;
using Snap.Hutao.Remastered.Core.Text.Json;
using Snap.Hutao.Remastered.Model.Entity;
using Snap.Hutao.Remastered.Model.Intrinsic;
using Snap.Hutao.Remastered.Service.Yae.Achievement;
using Snap.Hutao.Remastered.Service.Yae.PlayerStore;
using System.Collections.Immutable;
using System.IO;
using System.Text.Json.Nodes;

namespace Snap.Hutao.Remastered.Test.RuntimeBehavior;

[TestClass]
public sealed class YaeConfigurationTest
{
    [TestMethod]
    [DataRow(null, false)]
    [DataRow("null", false)]
    [DataRow("0", false)]
    [DataRow("42", false)]
    [DataRow("43", false)]
    [DataRow("44", true)]
    public void AvatarIsOptionalAndNeverDuplicatesARequiredCommand(string? avatar, bool expectAvatar)
    {
        JsonObject source = Configuration();
        if (avatar is not null)
        {
            source["nativeConfig"]!["avatarCmdId"] = JsonNode.Parse(avatar);
        }

        var fields = source.Deserialize(YaeTestJsonContext.Default.AchievementFieldId)!;
        foreach (bool oversea in new[] { false, true })
        {
            var target = TargetNativeConfiguration.Create(fields.NativeConfig, oversea);
            Assert.AreEqual(43U, target.AchievementCmdId);
            Assert.AreEqual(expectAvatar ? 44U : (uint?)null, target.AvatarCmdId);
            uint[] expected = expectAvatar ? [42, 44] : [42];
            CollectionAssert.AreEqual(expected, target.GetBackpackCommandIds().ToArray());
        }
    }

    [TestMethod]
    [DataRow("achievementCmdId")]
    [DataRow("storeCmdId")]
    [DataRow("methodRva")]
    public void RequiredConfigurationStillRejectsMissingFields(string property)
    {
        JsonObject source = Configuration();
        source["nativeConfig"]!.AsObject().Remove(property);
        Assert.Throws<JsonException>(() => source.Deserialize(YaeTestJsonContext.Default.AchievementFieldId));
    }

    [TestMethod]
    public void AchievementImportReadsFieldsWithoutAvatarConfiguration()
    {
        var fields = Configuration().Deserialize(YaeTestJsonContext.Default.AchievementFieldId)!;
        var result = AchievementParser.Parse(Achievements(fields), fields);
        Assert.IsNotNull(result);
        Assert.AreEqual(21, result.List.Length);
        Assert.AreEqual(21U, result.List[^1].Id);
        Assert.AreEqual(7U, result.List[^1].Current);
        Assert.AreEqual(AchievementStatus.STATUS_FINISHED, result.List[^1].Status);
        Assert.AreEqual(1700000000L, result.List[^1].Timestamp);
        Assert.IsNull(AchievementParser.Parse(ByteString.Empty, fields));
    }

    [TestMethod]
    public void TruncatedAchievementMessageRejectsEvenALargeReadablePrefix()
    {
        var fields = Configuration().Deserialize(YaeTestJsonContext.Default.AchievementFieldId)!;
        ByteString valid = Achievements(fields);
        ByteString truncated = ByteString.CopyFrom([.. valid, 10, 20, 1]);
        Assert.IsNull(AchievementParser.Parse(truncated, fields));
    }

    [TestMethod]
    public void AchievementParserAllowsOneOptionalListAndSkipsUnrelatedScalar()
    {
        var fields = Configuration().Deserialize(YaeTestJsonContext.Default.AchievementFieldId)!;
        ByteString valid = Achievements(fields);
        // A packed optional goal list need not form an achievement submessage.
        ByteString extended = ByteString.CopyFrom([16, 7, 26, 1, 128, .. valid]);
        Assert.AreEqual(21, AchievementParser.Parse(extended, fields)?.List.Length);
        ByteString repeatedFailure = ByteString.CopyFrom([.. extended, 34, 1, 128]);
        Assert.IsNull(AchievementParser.Parse(repeatedFailure, fields));
    }

    [TestMethod]
    public void BackpackWorksWithAndWithoutEquipmentOwners()
    {
        Guid archive = Guid.NewGuid();
        ByteString data = Store(
            new Item { ItemId = 1, Material = new Material { Count = 15 } },
            new Item { ItemId = 2, Guid = 100, Equip = new Equip { Weapon = new Weapon { Level = 50 } } },
            new Item { ItemId = 3, Guid = 101, Equip = new Equip { Reliquary = new Reliquary { Level = 5 } } });
        Assert.IsTrue(PlayerStoreParser.TryParseToBackpackItems(data, archive, ImmutableDictionary<ulong, uint>.Empty, out var items));
        Assert.AreEqual(3, items.Length);
        Assert.IsTrue(items.All(item => item.ArchiveId == archive && item.EquippedAvatarId is null));
        Assert.AreEqual(15U, items[0].Count);
        Assert.AreEqual(50U, items[1].Level);
        Assert.AreEqual(5U, items[2].Level);

        var owners = ImmutableDictionary<ulong, uint>.Empty.Add(100, 31);
        Assert.IsTrue(PlayerStoreParser.TryParseToBackpackItems(data, archive, owners, out var equipped));
        Assert.AreEqual(31U, equipped[1].EquippedAvatarId);
        Assert.AreEqual(0U, equipped[2].EquippedAvatarId);
    }

    [TestMethod]
    public void InvalidOrTruncatedInventoryCannotReplaceAnArchive()
    {
        ByteString valid = Store(new Item { ItemId = 1, Material = new Material { Count = 5 } });
        ByteString truncated = ByteString.CopyFrom([.. valid, 10, 20, 1]);
        foreach (ByteString data in new[] { ByteString.Empty, Store(new Item { Material = new Material() }), truncated })
        {
            Assert.IsFalse(PlayerStoreParser.TryParseToBackpackItems(data, Guid.NewGuid(), ImmutableDictionary<ulong, uint>.Empty, out var items));
            Assert.IsTrue(items.IsDefaultOrEmpty);
        }
    }

    private static ByteString Achievements(AchievementFieldId fields) => Encode(output =>
    {
        for (uint i = 1; i <= 21; i++)
        {
            output.WriteTag(1, WireFormat.WireType.LengthDelimited);
            output.WriteBytes(Encode(row =>
            {
                row.WriteTag(fields.Id, WireFormat.WireType.Varint);
                row.WriteUInt32(i);
                row.WriteTag(fields.Status, WireFormat.WireType.Varint);
                row.WriteUInt32((uint)AchievementStatus.STATUS_FINISHED);
                row.WriteTag(fields.CurrentProgress, WireFormat.WireType.Varint);
                row.WriteUInt32(7);
                row.WriteTag(fields.FinishTimestamp, WireFormat.WireType.Varint);
                row.WriteUInt32(1700000000);
            }));
        }
    });

    private static ByteString Store(params Item[] items) => Encode(output =>
    {
        foreach (Item item in items)
        {
            output.WriteTag(1, WireFormat.WireType.LengthDelimited);
            output.WriteMessage(item);
        }
    });

    private static ByteString Encode(Action<CodedOutputStream> write)
    {
        using MemoryStream bytes = new();
        using CodedOutputStream output = new(bytes, leaveOpen: true);
        write(output);
        output.Flush();
        return ByteString.CopyFrom(bytes.ToArray());
    }

    private static JsonObject Configuration()
    {
        JsonObject source = JsonNode.Parse("""
            {
              "id": 1, "status": 2, "currentProgress": 3, "totalProgress": 4, "finishTimestamp": 5,
              "nativeConfig": {"storeCmdId": 42, "achievementCmdId": 43, "methodRva": {}}
            }
            """)!.AsObject();
        foreach (string region in new[] { "chinese", "oversea" })
        {
            JsonObject values = new();
            foreach (var property in YaeTestJsonContext.Default.GetTypeInfo(typeof(MethodRva))!.Properties)
            {
                values[property.Name] = 0;
            }

            source["nativeConfig"]!["methodRva"]![region] = values;
        }

        return source;
    }
}
