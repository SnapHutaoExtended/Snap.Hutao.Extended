// Licensed under the MIT license.

using System.IO;
using System.Text.Json;

namespace Snap.Hutao.Remastered.Core.Database;

internal sealed record LegacyDataSource(string Edition, string Folder)
{
    public static List<LegacyDataSource> Find(string local, string documents, string destination)
    {
        List<LegacyDataSource> sources = [];
        HashSet<string> seen = new(StringComparer.OrdinalIgnoreCase)
        {
            Path.TrimEndingDirectorySeparator(Path.GetFullPath(destination)),
        };

        AddUnpackaged("Snap.Furina", "Snap.Furina.Client");
        AddUnpackaged("Snap.Hutao.Remastered", "SnapHutaoRemastered");
        if (Path.IsPathFullyQualified(documents))
        {
            Add("Snap.Hutao", Path.Combine(documents, "Hutao"));
        }

        // Only check the known package families and the current user's data folders.
        string packages = Path.Combine(local, "Packages");
        if (Directory.Exists(packages))
        {
            try
            {
                EnumerationOptions options = new() { IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
                foreach (string directory in Directory.EnumerateDirectories(packages, "*", options))
                {
                    string name = Path.GetFileName(directory);
                    string? edition = name.Split('_', 2)[0].ToUpperInvariant() switch
                    {
                        "SNAP.FURINA.CLIENT" => "Snap.Furina",
                        "60568DGPSTUDIO.SNAPHUTAO" => "Snap.Hutao",
                        "E8B6E2B3-D2A0-4435-A81D-2A16AAF405C8" or "SNAP.HUTAO.REMASTERED" => "Snap.Hutao.Remastered",
                        _ => null,
                    };
                    if (edition is not null)
                    {
                        Add(edition, Path.Combine(directory, "LocalState", "Hutao"));
                    }
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // The manual folder picker is available even if package discovery fails.
            }
        }

        return sources;

        void AddUnpackaged(string edition, string name)
        {
            string folder = Path.Combine(local, name);
            Add(edition, folder);
            string settings = Path.Combine(folder, "settings.json");
            if (!File.Exists(settings))
            {
                return;
            }

            try
            {
                using FileStream file = File.OpenRead(settings);
                using JsonDocument document = JsonDocument.Parse(file);
                if (document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("Snap::Hutao::Application::DataFolderPath", out JsonElement value)
                    && value.ValueKind == JsonValueKind.String
                    && value.GetString() is { Length: > 0 } configured
                    && Path.IsPathFullyQualified(configured)
                    && char.IsAsciiLetter(configured[0]) && configured[1] == ':')
                {
                    Add(edition, configured);
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
            {
                // A damaged settings file must not block other sources or the first-run guide.
            }
        }

        void Add(string edition, string directory)
        {
            string path = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directory));
            if (seen.Add(path) && File.Exists(Path.Combine(path, DatabaseSchema.UserDatabaseFileName)))
            {
                sources.Add(new(edition, path));
            }
        }
    }
}
