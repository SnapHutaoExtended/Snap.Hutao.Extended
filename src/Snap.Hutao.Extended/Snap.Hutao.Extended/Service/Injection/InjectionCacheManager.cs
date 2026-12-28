// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using Snap.Hutao.Extended.Core;
using System.IO;

namespace Snap.Hutao.Extended.Service.Injection;

public static class InjectionCacheManager
{
    public static string CacheRoot => Path.Combine(HutaoRuntime.LocalCacheDirectory, "Injection");

    public static string CreateSessionDirectory()
    {
        string directory = Path.Combine(CacheRoot, "sessions", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return directory;
    }

    public static bool TryDelete(string directory)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                File.SetAttributes(directory, FileAttributes.Normal);
                foreach (string file in Directory.EnumerateFiles(directory, "*", SearchOption.AllDirectories))
                {
                    File.SetAttributes(file, FileAttributes.Normal);
                }

                Directory.Delete(directory, recursive: true);
            }

            return !Directory.Exists(directory);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    public static bool TryCleanupAll()
    {
        return TryDelete(CacheRoot);
    }
}
