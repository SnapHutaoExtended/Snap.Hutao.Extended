// Copyright (c) DGP Studio. All rights reserved.
// Licensed under the MIT license.

using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using Microsoft.Windows.AppNotifications;
using Snap.Hutao.Remastered.Core.Database;
using Snap.Hutao.Remastered.Core.IO;
using Snap.Hutao.Remastered.Core.IO.Hashing;
using Snap.Hutao.Remastered.Core.Setting;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Windows.ApplicationModel;
using Windows.Storage;

namespace Snap.Hutao.Remastered.Core;

public static class HutaoRuntime
{
    public static Version Version { get; } = RuntimeEnvironment.IsPackaged ? Package.Current.Id.Version.ToVersion() : AppVersion.CurrentVersion;

    public static string UserAgent { get; } = $"Snap Hutao/{Version}";

    public static string DataDirectory => DatabaseStartup.CurrentFolder;

    public static string LocalCacheDirectory { get; } = RuntimeEnvironment.IsPackaged
        ? ApplicationData.Current.LocalCacheFolder.Path
        : Path.Combine(AppDataPaths.UnpackagedRoot, "Cache");

    /// <summary>
    /// 对应 <c>ms-appdata:///local/</c> 的本地数据目录。
    /// 磁贴通知的图片地址在官方 schema 里只列出 <c>ms-appx:///</c>、<c>ms-appdata:///local/</c>
    /// 与 <c>http(s)://</c>，没有 localcache 协议，因此需要被磁贴引用的文件放在这里。
    /// 实测（2026-11，Windows 11 22631）：<c>ms-appdata:///localcache/</c> 与裸 Windows 路径
    /// 也能被磁贴渲染，但它们不在文档里、缺少跨版本保证，所以仍用官方形式。
    /// </summary>
    public static string LocalFolderDirectory { get; } = RuntimeEnvironment.IsPackaged
        ? ApplicationData.Current.LocalFolder.Path
        : Path.Combine(AppDataPaths.UnpackagedRoot, "LocalFolder");

    public static string FamilyName { get; } = RuntimeEnvironment.IsPackaged
        ? Package.Current.Id.FamilyName
        : "Snap.Hutao.Extended";

    public static string DeviceId { get; } = InitializeDeviceId();

    public static WebView2Version WebView2Version { get; } = InitializeWebView2();

    public static bool IsProcessElevated { get; } = LocalSetting.Get(SettingKeys.OverrideElevationRequirement, false) || Environment.IsPrivilegedProcess;

    // Query the optional notification provider only once XAML is ready. WinRT
    // activation can be temporarily unavailable just after an MSIX upgrade.
    public static bool IsAppNotificationEnabled { get; private set; }

    internal static void InitializeNotificationSetting()
    {
        try
        {
            IsAppNotificationEnabled = AppNotificationManager.Default.Setting is AppNotificationSetting.Enabled or AppNotificationSetting.Unsupported;
        }
        catch (Exception error) when (IsNotificationUnavailable(error))
        {
            IsAppNotificationEnabled = false;
        }
    }

    internal static bool IsNotificationUnavailable(Exception error) => error is UnauthorizedAccessException
        or System.Runtime.InteropServices.COMException or TypeInitializationException or InvalidOperationException
        or NotSupportedException or FileNotFoundException or TypeLoadException;

    public static string? GetDisplayName()
    {
        // AppNameAndVersion
        // AppDevNameAndVersion
        // AppElevatedNameAndVersion
        // AppElevatedDevNameAndVersion
        string name = new StringBuilder()
            .Append("App")
            .AppendIf(IsProcessElevated, "Elevated")
#if DEBUG
            .Append("Dev")
#endif
            .Append("NameAndVersion")
            .ToString();

        Debug.Assert(XamlApplicationLifetime.CultureInfoInitialized);
        string? displayName = SH.GetString(name, Version);
        return displayName is null ? null : string.Intern(displayName);
    }

    public static string? GetDisplayNameForNotifyIcon()
    {
        // AppName
        // AppDevName
        string name = new StringBuilder()
            .Append("App")
#if DEBUG
            .Append("Dev")
#endif
            .Append("Name")
            .ToString();

        Debug.Assert(XamlApplicationLifetime.CultureInfoInitialized);
        string? displayName = SH.GetString(name);
        return displayName is null ? null : string.Intern(displayName);
    }

    public static ValueFile GetDataDirectoryFile(string fileName)
    {
        return string.Intern(Path.Combine(DataDirectory, fileName));
    }

    public static ValueFile GetDataUpdateCacheDirectoryFile(string fileName)
    {
        string directory = Path.Combine(DataDirectory, "UpdateCache");
        Directory.CreateDirectory(directory);
        return string.Intern(Path.Combine(directory, fileName));
    }

    public static ValueDirectory GetDataServerCacheDirectory()
    {
        string directory = Path.Combine(DataDirectory, "ServerCache");
        Directory.CreateDirectory(directory);
        return string.Intern(directory);
    }

    public static ValueDirectory GetDataBackgroundDirectory()
    {
        string directory = Path.Combine(DataDirectory, "Background");
        Directory.CreateDirectory(directory);
        return string.Intern(directory);
    }

    public static ValueDirectory GetDataScreenshotDirectory()
    {
        string directory = Path.Combine(DataDirectory, "Screenshot");
        Directory.CreateDirectory(directory);
        return string.Intern(directory);
    }

    public static ValueDirectory GetDataRepositoryDirectory()
    {
        string directory = Path.Combine(DataDirectory, "Repository");
        Directory.CreateDirectory(directory);
        return string.Intern(directory);
    }

    public static ValueDirectory GetLocalCacheImageCacheDirectory()
    {
        string directory = Path.Combine(LocalCacheDirectory, "ImageCache");
        Directory.CreateDirectory(directory);
        return string.Intern(directory);
    }

    public static string GetWebView2UserDataDirectory()
    {
        string directory = Path.Combine(DataDirectory, "WebView2");
        Directory.CreateDirectory(directory);
        return directory;
    }

    private static string InitializeDeviceId()
    {
        string userName = Environment.UserName;
        object? machineGuid = Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Cryptography\", "MachineGuid", userName);
        return Hash.ToHexString(HashAlgorithmName.MD5, $"{userName}{machineGuid}");
    }

    private static WebView2Version InitializeWebView2()
    {
        try
        {
            string version = CoreWebView2Environment.GetAvailableBrowserVersionString();
            return new(version, version, true);
        }
        catch (FileNotFoundException)
        {
            return new(string.Empty, SH.CoreWebView2HelperVersionUndetected, false);
        }
    }
}
