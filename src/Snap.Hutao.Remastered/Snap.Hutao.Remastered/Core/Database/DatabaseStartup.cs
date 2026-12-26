// Licensed under the MIT license.

using Microsoft.Data.Sqlite;
using Snap.Hutao.Remastered.Core.Setting;
using Snap.Hutao.Remastered.Win32;
using System.Globalization;
using System.IO;
using Windows.Storage;

namespace Snap.Hutao.Remastered.Core.Database;

internal static class DatabaseStartup
{
    private static string? current;

    public static string CurrentFolder => current ?? throw new InvalidOperationException("The user database has not been selected.");

    private static string Local => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

    private static string Home => AppDataPaths.ProfileRoot ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments, Environment.SpecialFolderOption.DoNotVerify), "Hutao");

    public static bool IsPackageFolder(string folder) => new UserDatabaseStore(Local, Home).PackageOwned(folder);

    public static void RequestSwitch(string folder)
    {
        folder = UserDatabaseStore.Normalize(folder);
        if (!UserDatabaseStore.Exists(UserDatabaseStore.Database(folder)))
        {
            throw new FileNotFoundException(SH.ViewGuideImportUserDatabaseMissing);
        }

        LocalSetting.Set(SettingKeys.RequestedDatabase, folder);
    }

    public static bool TryInitialize(bool interactive)
    {
        try
        {
            string approved = LocalSetting.Get(SettingKeys.SelectedDatabase, string.Empty);
            string requested = LocalSetting.Get(SettingKeys.RequestedDatabase, string.Empty);
            string configured = LocalSetting.Get(AppDataPaths.DataDirectorySettingKey, string.Empty);
            UserDatabaseStore store = new(Local, Home);
            if (!interactive)
            {
                // A scheduled refresh must never create, choose or upgrade a file.
                if (string.IsNullOrEmpty(approved) || !string.IsNullOrEmpty(requested)
                    || store.PackageOwned(approved) || store.RememberedFolder() is not { } saved
                    || !UserDatabaseStore.Same(approved, saved)
                    || !DatabaseSchema.IsCurrent(UserDatabaseStore.Database(approved), verifyIntegrity: false))
                {
                    return false;
                }

                current = approved;
                return true;
            }

            DatabaseOpenResult? result;
            if (AppDataPaths.ProfileRoot is not null)
            {
                // Development profiles never inspect or change the regular user's databases.
                string folder = !string.IsNullOrWhiteSpace(requested) ? requested :
                    !string.IsNullOrWhiteSpace(configured) ? configured : Home;
                result = UserDatabaseStore.Occupied(folder) || !string.IsNullOrEmpty(approved) || !string.IsNullOrEmpty(requested)
                    ? store.Open(folder, previouslySelected: !string.IsNullOrEmpty(approved) && UserDatabaseStore.Same(folder, approved))
                    : store.CreateFresh(folder);
            }
            else
            {
                string? package = RuntimeEnvironment.IsPackaged ? Path.Combine(ApplicationData.Current.LocalFolder.Path, "Hutao") : null;
                string oldFolder = LocalSetting.Get(SettingKeys.PreviousDataDirectoryToDelete, string.Empty);
                result = store.Resolve(configured, oldFolder, requested, approved, package, DatabaseChoiceDialog.Choose);
            }

            if (result is null)
            {
                return false;
            }

            store.Remember(result.Folder);
            LocalSetting.Set(AppDataPaths.DataDirectorySettingKey, result.Folder);
            LocalSetting.Set(SettingKeys.SelectedDatabase, result.Folder);
            LocalSetting.Set(SettingKeys.RequestedDatabase, string.Empty);
            LocalSetting.Set(SettingKeys.PreviousDataDirectoryToDelete, string.Empty);
            current = result.Folder;
            return true;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or SqliteException or UnauthorizedAccessException
            or ArgumentException or InvalidOperationException or System.Runtime.InteropServices.COMException or EntryPointNotFoundException)
        {
            if (interactive)
            {
                // Never fall through to EF's create-if-missing behavior. A failed
                // manual switch can be retried from the still-active database.
                LocalSetting.Set(SettingKeys.RequestedDatabase, string.Empty);
                string message = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh"
                    ? "无法安全打开 Userdata.db，启动已停止。请关闭其他版本的胡桃，检查数据库和目录是否可用后重试。未使用空数据库。"
                    : "Cannot safely open Userdata.db. Close other copies of Snap Hutao, check the original folder and try again. No empty database was substituted.";
                HutaoNative.Instance.ShowErrorMessage("Snap.Hutao.Extended", $"{message}\n\n{ex.Message}");
            }

            return false;
        }
    }
}
