// Copyright (c) SnapHutaoExtended. All rights reserved.
// Licensed under the MIT license.

using CommunityToolkit.Mvvm.ComponentModel;
using Snap.Hutao.Extended.Core;
using Snap.Hutao.Extended.Service.Game;
using Snap.Hutao.Extended.Service.Game.Configuration;
using Snap.Hutao.Extended.Service.Hutao;
using Snap.Hutao.Extended.Web.Hutao.Injection;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text.Json;

namespace Snap.Hutao.Extended.Service.Injection;

[Service(ServiceLifetime.Singleton)]
public sealed partial class InjectionAccessService : ObservableObject
{
    private const int ProtocolVersion = InjectionLeaseVerifier.SupportedProtocolVersion;

    private const long MaximumArtifactSize = 64 * 1024 * 1024;

    private readonly SemaphoreSlim operationLock = new(1, 1);
    private readonly HutaoUserOptions hutaoUserOptions;
    private readonly GameInstallationService gameInstallationService;
    private readonly LaunchOptions launchOptions;
    private readonly HutaoInjectionClient injectionClient;
    private readonly ITaskContext taskContext;
    private PreparedInjection? currentPrepared;

    [GeneratedConstructor]
    public partial InjectionAccessService(IServiceProvider serviceProvider);

    [ObservableProperty]
    public partial bool CanEnable { get; set; }

    [ObservableProperty]
    public partial string? DenialReason { get; set; }

    public PreparedInjection? CurrentPrepared => Volatile.Read(ref currentPrepared);

    public async ValueTask RefreshAsync(CancellationToken token = default)
    {
        await operationLock.WaitAsync(token).ConfigureAwait(false);
        try
        {
            await RefreshCoreAsync(token).ConfigureAwait(false);
        }
        finally
        {
            operationLock.Release();
        }
    }

    public async ValueTask<PreparedInjection?> PrepareLaunchAsync(string gameVersion, CancellationToken token = default)
    {
        await operationLock.WaitAsync(token).ConfigureAwait(false);
        try
        {
            (InjectionStatusResponse? status, string failure) = await GetAuthorizedStatusAsync(gameVersion, token).ConfigureAwait(false);
            if (status?.Artifact is not { } artifact)
            {
                await MarkDeniedAsync(failure).ConfigureAwait(false);
                return null;
            }

            string? sessionDirectory = null;
            try
            {
                sessionDirectory = InjectionCacheManager.CreateSessionDirectory();
                string bundlePath = Path.Combine(sessionDirectory, "bundle.zip");
                string accessToken = await hutaoUserOptions.GetAccessTokenAsync(token).ConfigureAwait(false) ?? throw new InjectionClientException("AccountRequired", "A Hu Tao Cloud account is required.");
                await injectionClient.DownloadBundleAsync(accessToken, gameVersion, ProtocolVersion, bundlePath, token).ConfigureAwait(false);
                VerifyFile(bundlePath, artifact.BundleSize, artifact.BundleSha256);
                if (!IsPlainFileName(artifact.FileName) || !IsPlainFileName(artifact.FullTrustFileName))
                {
                    throw new InjectionClientException("InvalidArtifactMetadata", "The artifact file names are invalid.");
                }

                string payloadDirectory = Path.Combine(sessionDirectory, "payload");
                string helperDirectory = Path.Combine(sessionDirectory, "helper");
                Directory.CreateDirectory(payloadDirectory);
                Directory.CreateDirectory(helperDirectory);
                string islandPath = Path.Combine(payloadDirectory, artifact.FileName);
                string helperPath = Path.Combine(helperDirectory, artifact.FullTrustFileName);
                using (ZipArchive archive = ZipFile.OpenRead(bundlePath))
                {
                    ExtractVerified(archive, artifact.FileName, islandPath, artifact.Size, artifact.Sha256);
                    ExtractVerified(archive, artifact.FullTrustFileName, helperPath, artifact.FullTrustSize, artifact.FullTrustSha256);
                }

                if (!InjectionPluginSignatureVerifier.Verify(islandPath, out string signatureFailure))
                {
                    throw new InjectionClientException(signatureFailure, "The injection plugin failed signer or Authenticode verification.");
                }

                if (!InjectionLeaseVerifier.TryValidate(status.Lease, gameVersion, ProtocolVersion, artifact.Sha256, out string leaseFailure))
                {
                    throw new InjectionClientException(leaseFailure, "The injection lease became invalid during download.");
                }

                File.Delete(bundlePath);
                PreparedInjection prepared = new()
                {
                    SessionDirectory = sessionDirectory,
                    IslandDllPath = islandPath,
                    FullTrustPath = helperPath,
                    GameVersion = gameVersion,
                    Lease = status.Lease!,
                    ArtifactSha256 = artifact.Sha256,
                };
                Volatile.Write(ref currentPrepared, prepared);
                await MarkAllowedAsync().ConfigureAwait(false);
                return prepared;
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                CleanupSession(sessionDirectory);
                throw;
            }
            catch (Exception ex) when (ex is InjectionClientException or HttpRequestException or IOException or UnauthorizedAccessException or InvalidDataException or CryptographicException or JsonException)
            {
                CleanupSession(sessionDirectory);
                await MarkDeniedAsync(ex is InjectionClientException clientError ? clientError.Reason : "ArtifactValidationFailed").ConfigureAwait(false);
                return null;
            }
        }
        finally
        {
            operationLock.Release();
        }
    }

    public void ReleasePrepared(PreparedInjection? prepared)
    {
        if (prepared is not null)
        {
            Interlocked.CompareExchange(ref currentPrepared, null, prepared);
        }
    }

    private async ValueTask RefreshCoreAsync(CancellationToken token)
    {
        GameInstallationInfo? installation = await gameInstallationService.RefreshAsync(token).ConfigureAwait(false);
        if (installation?.InstalledVersion is not { } installedVersion || installation.HasVersionConflict)
        {
            await MarkDeniedAsync("GameVersionUnavailable").ConfigureAwait(false);
            return;
        }

        string gameVersion = installedVersion.ToString(3);
        (InjectionStatusResponse? status, string failure) = await GetAuthorizedStatusAsync(gameVersion, token).ConfigureAwait(false);
        if (status is null)
        {
            await MarkDeniedAsync(failure).ConfigureAwait(false);
            return;
        }

        await MarkAllowedAsync().ConfigureAwait(false);
    }

    private async ValueTask<(InjectionStatusResponse? Status, string Failure)> GetAuthorizedStatusAsync(string gameVersion, CancellationToken token)
    {
        try
        {
            string? accessToken = await hutaoUserOptions.GetAccessTokenAsync(token).ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return (null, "AccountRequired");
            }

            InjectionStatusResponse status = await injectionClient.GetStatusAsync(accessToken, gameVersion, ProtocolVersion, token).ConfigureAwait(false);
            if (!status.Allowed)
            {
                return (null, string.IsNullOrWhiteSpace(status.Reason) ? "NotAllowed" : status.Reason);
            }

            if (status.ProtocolVersion != ProtocolVersion || status.Artifact is not { } artifact || !IsSha256Hex(artifact.BundleSha256) || !IsSha256Hex(artifact.Sha256) || !IsSha256Hex(artifact.FullTrustSha256) || artifact.BundleSize is <= 0 or > MaximumArtifactSize || artifact.Size is <= 0 or > MaximumArtifactSize || artifact.FullTrustSize is <= 0 or > MaximumArtifactSize)
            {
                return (null, "InvalidArtifactMetadata");
            }

            if (!InjectionLeaseVerifier.TryValidate(status.Lease, gameVersion, ProtocolVersion, artifact.Sha256, out string leaseFailure))
            {
                return (null, leaseFailure);
            }

            return (status, string.Empty);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            return (null, "ServerUnreachable");
        }
        catch (InjectionClientException ex)
        {
            return (null, ex.Reason);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException or CryptographicException or FormatException)
        {
            return (null, "ServerUnreachable");
        }
    }

    private async ValueTask MarkAllowedAsync()
    {
        await taskContext.SwitchToMainThreadAsync();
        DenialReason = null;
        CanEnable = true;
    }

    private async ValueTask MarkDeniedAsync(string reason)
    {
        await taskContext.SwitchToMainThreadAsync();
        DenialReason = reason;
        CanEnable = false;
        Interlocked.Exchange(ref currentPrepared, null);
        launchOptions.IsIslandEnabled.Value = false;
    }

    private void CleanupSession(string? directory)
    {
        if (directory is not null)
        {
            InjectionCacheManager.TryDelete(directory);
        }
    }

    private static void VerifyFile(string path, long expectedSize, string expectedSha256)
    {
        FileInfo file = new(path);
        if (file.Length != expectedSize)
        {
            throw new InjectionClientException("BundleSizeMismatch", "The injection bundle size does not match the authorized artifact.");
        }

        using FileStream stream = file.OpenRead();
        string hash = Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();
        if (!string.Equals(hash, expectedSha256, StringComparison.OrdinalIgnoreCase))
        {
            throw new InjectionClientException("BundleHashMismatch", "The injection bundle hash does not match the authorized artifact.");
        }
    }

    private static void ExtractVerified(ZipArchive archive, string entryName, string destinationPath, long expectedSize, string expectedSha256)
    {
        ZipArchiveEntry? entry = archive.Entries.SingleOrDefault(item => string.Equals(item.FullName, entryName, StringComparison.Ordinal));
        if (entry is null || entry.Length != expectedSize)
        {
            throw new InjectionClientException("ArchiveEntryMismatch", "The authorized injection bundle is missing a declared entry.");
        }

        using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using Stream input = entry.Open();
        using FileStream output = new(destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        byte[] buffer = new byte[64 * 1024];
        long total = 0;
        while (true)
        {
            int read = input.Read(buffer);
            if (read == 0)
            {
                break;
            }

            total += read;
            if (total > expectedSize)
            {
                throw new InjectionClientException("ArchiveEntryMismatch", "An injection bundle entry exceeds its declared size.");
            }

            output.Write(buffer, 0, read);
            hash.AppendData(buffer, 0, read);
        }

        if (total != expectedSize || !string.Equals(Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(), expectedSha256, StringComparison.OrdinalIgnoreCase))
        {
            throw new InjectionClientException("ArchiveEntryHashMismatch", "An injection bundle entry failed hash verification.");
        }
    }

    private static bool IsPlainFileName(string value)
    {
        return !string.IsNullOrWhiteSpace(value) && value == Path.GetFileName(value) && value.IndexOfAny(['/', '\\', ':', '\0']) < 0;
    }

    private static bool IsSha256Hex(string value)
    {
        return value.Length == 64 && value.All(static c => c is >= '0' and <= '9' or >= 'a' and <= 'f' or >= 'A' and <= 'F');
    }
}
