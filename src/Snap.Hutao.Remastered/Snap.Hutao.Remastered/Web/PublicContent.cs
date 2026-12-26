// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

namespace Snap.Hutao.Remastered.Web;

/// <summary>Anonymous downloads never require the account or API server.</summary>
internal static class PublicContent
{
    internal const string Static = "https://static-hutao.dakang233.com";
    internal const string Docs = "https://docs.hutao.dakang233.com";
    internal const string RepositoryCatalog = Static + "/git-repository/all.json";
    internal const string ReleaseManifest = Static + "/patch/hutao.json";
    internal const string Descriptor = Static + "/_assets/Snap.Hutao.Extended.appinstaller";

    private const string ImagePrefix = Static + "/static/raw/";
    private const string OldImagePrefix = "https://hutao.dakang233.com/static/raw/";

    // Domain changes must not invalidate the URL hashes of already-downloaded images.
    internal static string ImageCacheIdentity(string url)
    {
        return url.StartsWith(ImagePrefix, StringComparison.OrdinalIgnoreCase)
            ? OldImagePrefix + url[ImagePrefix.Length..]
            : url;
    }

    internal static Uri ImageDownloadUri(Uri uri)
    {
        return uri.IsAbsoluteUri && uri.AbsoluteUri.StartsWith(OldImagePrefix, StringComparison.OrdinalIgnoreCase)
            ? new Uri(ImagePrefix + uri.AbsoluteUri[OldImagePrefix.Length..])
            : uri;
    }

    internal static string LatestNotes(string locale)
    {
        string language = locale switch
        {
            "CHS" => "zh",
            "CHT" => "tw",
            "JP" => "jp",
            "RU" => "ru",
            "ID" => "id",
            _ => "en",
        };
        return $"{Docs}/{language}/statements/latest.html";
    }
}
