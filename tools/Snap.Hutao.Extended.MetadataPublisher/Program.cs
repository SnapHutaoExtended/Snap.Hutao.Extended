// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core.Text.Json;
using Snap.Hutao.Extended.Service.Metadata;
using Snap.Hutao.Extended.Service.Metadata.Provider.Proto;
using Snap.Hutao.Extended.Service.Metadata.Provider.Proto.Wire;
using System.Collections.Immutable;
using System.Globalization;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;

namespace Snap.Hutao.Extended.MetadataPublisher;

internal static class Program
{
    public static int Main(string[] args)
    {
        if (args.Length is < 4 or > 5)
        {
            Console.Error.WriteLine("Snap.Hutao.Extended.MetadataPublisher <managed-client-publish> <snapshot>/Genshin <output> <game-version> [locale|--combine-existing]");
            return 2;
        }

        string publish = Path.GetFullPath(args[0]);
        AssemblyLoadContext.Default.Resolving += (context, name) =>
        {
            string path = Path.Combine(publish, $"{name.Name}.dll");
            return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
        };

        return Run(args);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Run(string[] args)
    {
        string root = Path.GetFullPath(args[1]);
        string output = Path.GetFullPath(args[2]);
        Version game = Version.Parse(args[3]);
        if (game.Major < 1)
        {
            throw new InvalidDataException("Specify the game version of the snapshot.");
        }

        Directory.CreateDirectory(output);
        bool combineExisting = args.Length == 5 && args[4] == "--combine-existing";
        List<string> locales = new();
        foreach (string languagePath in Directory.EnumerateDirectories(root).Order(StringComparer.Ordinal))
        {
            string locale = Path.GetFileName(languagePath);
            if (args.Length == 5 && !combineExisting && locale != args[4])
            {
                continue;
            }

            if (locale.Length is < 2 or > 3 || !locale.All(char.IsAsciiLetterUpper))
            {
                throw new InvalidDataException($"Invalid locale directory {locale}");
            }

            if (!combineExisting)
            {
                PublishLocale(languagePath, locale, output, game);
            }

            locales.Add(locale);
        }

        if (locales.Count == 0)
        {
            return 1;
        }

        if (args.Length == 4 || combineExisting)
        {
            CombineLocales(output, game, locales);
        }

        return 0;
    }

    private static void PublishLocale(string languagePath, string locale, string output, Version version)
    {
        Dictionary<string, int> counts = new(StringComparer.Ordinal);
        LanguageMetadata shape = new();
        LanguageMetadata data = new()
        {
            Language = locale,
            Achievements = Load(shape.Achievements, MetadataCategories.Achievement),
            AchievementGoals = Load(shape.AchievementGoals, MetadataCategories.AchievementGoal),
            Avatars = Load(shape.Avatars, MetadataCategories.Avatar),
            AvatarCurves = Load(shape.AvatarCurves, MetadataCategories.AvatarCurve),
            AvatarPromotes = Load(shape.AvatarPromotes, MetadataCategories.AvatarPromote),
            BydMaterials = Load(shape.BydMaterials, MetadataCategories.BydMaterial),
            Chapters = Load(shape.Chapters, MetadataCategories.Chapter),
            Combines = Load(shape.Combines, MetadataCategories.Combine),
            CookRecipes = Load(shape.CookRecipes, MetadataCategories.CookRecipe),
            DisplayItems = Load(shape.DisplayItems, MetadataCategories.DisplayItem),
            GachaEvents = Load(shape.GachaEvents, MetadataCategories.GachaEvent),
            HardChallengeSchedules = Load(shape.HardChallengeSchedules, MetadataCategories.HardChallengeSchedule),
            HyperLinkNames = Load(shape.HyperLinkNames, MetadataCategories.HyperLinkName),
            MainQuests = Load(shape.MainQuests, MetadataCategories.MainQuest),
            Materials = Load(shape.Materials, MetadataCategories.Material),
            Monsters = Load(shape.Monsters, MetadataCategories.Monster),
            MonsterCurves = Load(shape.MonsterCurves, MetadataCategories.MonsterCurve),
            ProfilePictures = Load(shape.ProfilePictures, MetadataCategories.ProfilePicture),
            Reliquaries = Load(shape.Reliquaries, MetadataCategories.Reliquary),
            ReliquaryMainAffixes = Load(shape.ReliquaryMainAffixes, MetadataCategories.ReliquaryMainAffix),
            ReliquaryMainAffixLevels = Load(shape.ReliquaryMainAffixLevels, MetadataCategories.ReliquaryMainAffixLevel),
            ReliquarySets = Load(shape.ReliquarySets, MetadataCategories.ReliquarySet),
            ReliquarySubAffixes = Load(shape.ReliquarySubAffixes, MetadataCategories.ReliquarySubAffix),
            RoleCombatSchedules = Load(shape.RoleCombatSchedules, MetadataCategories.RoleCombatSchedule),
            TowerFloors = Load(shape.TowerFloors, MetadataCategories.TowerFloor),
            TowerLevels = Load(shape.TowerLevels, MetadataCategories.TowerLevel),
            TowerSchedules = Load(shape.TowerSchedules, MetadataCategories.TowerSchedule),
            Weapons = Load(shape.Weapons, MetadataCategories.Weapon),
            WeaponCurves = Load(shape.WeaponCurves, MetadataCategories.WeaponCurve),
            WeaponPromotes = Load(shape.WeaponPromotes, MetadataCategories.WeaponPromote),
        };

        if (counts.Count != MetadataCategories.All.Length)
        {
            throw new InvalidDataException("The client metadata categories changed. Update the publisher's mapping.");
        }

        Publish(output, $"GenshinMetadata.{locale}.hutaobin", version, [data], verified =>
        {
            if (verified.Languages.Length != 1 || verified.Languages[0].Language != locale
                || verified.Version?.Major != version.Major || verified.Version.Minor != version.Minor)
            {
                throw new InvalidDataException("Unexpected bundle header");
            }

            LanguageMetadata restored = verified.Languages[0];
            Check(MetadataCategories.Achievement, restored.Achievements);
            Check(MetadataCategories.AchievementGoal, restored.AchievementGoals);
            Check(MetadataCategories.Avatar, restored.Avatars);
            Check(MetadataCategories.AvatarCurve, restored.AvatarCurves);
            Check(MetadataCategories.AvatarPromote, restored.AvatarPromotes);
            Check(MetadataCategories.BydMaterial, restored.BydMaterials);
            Check(MetadataCategories.Chapter, restored.Chapters);
            Check(MetadataCategories.Combine, restored.Combines);
            Check(MetadataCategories.CookRecipe, restored.CookRecipes);
            Check(MetadataCategories.DisplayItem, restored.DisplayItems);
            Check(MetadataCategories.GachaEvent, restored.GachaEvents);
            Check(MetadataCategories.HardChallengeSchedule, restored.HardChallengeSchedules);
            Check(MetadataCategories.HyperLinkName, restored.HyperLinkNames);
            Check(MetadataCategories.MainQuest, restored.MainQuests);
            Check(MetadataCategories.Material, restored.Materials);
            Check(MetadataCategories.Monster, restored.Monsters);
            Check(MetadataCategories.MonsterCurve, restored.MonsterCurves);
            Check(MetadataCategories.ProfilePicture, restored.ProfilePictures);
            Check(MetadataCategories.Reliquary, restored.Reliquaries);
            Check(MetadataCategories.ReliquaryMainAffix, restored.ReliquaryMainAffixes);
            Check(MetadataCategories.ReliquaryMainAffixLevel, restored.ReliquaryMainAffixLevels);
            Check(MetadataCategories.ReliquarySet, restored.ReliquarySets);
            Check(MetadataCategories.ReliquarySubAffix, restored.ReliquarySubAffixes);
            Check(MetadataCategories.RoleCombatSchedule, restored.RoleCombatSchedules);
            Check(MetadataCategories.TowerFloor, restored.TowerFloors);
            Check(MetadataCategories.TowerLevel, restored.TowerLevels);
            Check(MetadataCategories.TowerSchedule, restored.TowerSchedules);
            Check(MetadataCategories.Weapon, restored.Weapons);
            Check(MetadataCategories.WeaponCurve, restored.WeaponCurves);
            Check(MetadataCategories.WeaponPromote, restored.WeaponPromotes);
        });
        Console.WriteLine($"{locale} categories={counts.Count} items={counts.Values.Sum()}");

        ImmutableArray<T> Load<T>(ImmutableArray<T> _, MetadataCategory category)
            where T : class
        {
            string name = category.Name;
            ImmutableArray<T> items;
            if (category.IsScattered)
            {
                items = [.. Directory.EnumerateFiles(Path.Combine(languagePath, name), "*.json")
                    .Order(StringComparer.Ordinal)
                    .Select(p => JsonSerializer.Deserialize<T>(File.ReadAllBytes(p), JsonOptions.Default)
                        ?? throw new InvalidDataException(p))];
            }
            else
            {
                string file = Path.Combine(languagePath, name + ".json");
                items = JsonSerializer.Deserialize<ImmutableArray<T>>(File.ReadAllBytes(file), JsonOptions.Default);
            }

            if (items.IsDefault || (category.IsScattered && items.IsEmpty))
            {
                throw new InvalidDataException($"{locale} has an invalid {name} category");
            }

            counts.Add(name, items.Length);
            return items;
        }

        void Check<T>(MetadataCategory category, ImmutableArray<T> items)
        {
            if (items.IsDefault || counts[category.Name] != items.Length)
            {
                throw new InvalidDataException($"Inconsistent {category.Name} after reading {locale} back");
            }
        }
    }

    private static void CombineLocales(string output, Version version, List<string> locales)
    {
        ImmutableArray<LanguageMetadata>.Builder languages = ImmutableArray.CreateBuilder<LanguageMetadata>(locales.Count);
        foreach (string locale in locales)
        {
            string input = Path.Combine(output, $"GenshinMetadata.{locale}.hutaobin");
            MetadataBundle bundle = MetadataBundleCodec.Read<MetadataBundle>(input, MetadataProtoModel.Instance);
            if (bundle.Languages.Length != 1 || bundle.Languages[0].Language != locale
                || bundle.Version?.Major != version.Major || bundle.Version.Minor != version.Minor
                || bundle.Version.Patch != Math.Max(version.Build, 0))
            {
                throw new InvalidDataException($"Inconsistent locale or version in {input}");
            }

            languages.Add(bundle.Languages[0]);
        }

        Publish(output, MetadataBundleConstants.BundleFileName, version, languages.MoveToImmutable(), verified =>
        {
            if (!verified.Languages.Select(language => language.Language).SequenceEqual(locales)
                || verified.Version?.Major != version.Major || verified.Version.Minor != version.Minor
                || verified.Version.Patch != Math.Max(version.Build, 0))
            {
                throw new InvalidDataException("Invalid combined metadata after reading it back");
            }
        });
    }

    private static void Publish(string output, string fileName, Version version,
        ImmutableArray<LanguageMetadata> languages, Action<MetadataBundle> validate)
    {
        MetadataBundle bundle = new()
        {
            Version = new() { Major = version.Major, Minor = version.Minor, Patch = Math.Max(version.Build, 0) },
            Info = new() { Publisher = "SnapHutaoExtended", GeneratedAt = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture) },
            Languages = languages,
        };
        string path = Path.Combine(output, fileName);
        string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            using (FileStream file = new(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                using Aes aes = Aes.Create();
                aes.Key = MetadataBundleCodec.AesKey;
                aes.GenerateIV();
                file.Write(aes.IV);
                using CryptoStream crypto = new(file, aes.CreateEncryptor(), CryptoStreamMode.Write);
                using ZLibStream zlib = new(crypto, CompressionLevel.SmallestSize);
                MetadataProtoModel.Instance.Serialize(zlib, bundle);
            }

            MetadataBundle verified = MetadataBundleCodec.Read<MetadataBundle>(temporary, MetadataProtoModel.Instance);
            validate(verified);
            File.Move(temporary, path, overwrite: true);
            Console.WriteLine($"{fileName} languages={languages.Length} bytes={new FileInfo(path).Length}");
        }
        finally
        {
            File.Delete(temporary);
        }
    }
}
