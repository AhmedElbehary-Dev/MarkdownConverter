using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading.Tasks;
using MarkdownConverter.Platform;

namespace MarkdownConverter.Desktop.Services;

public class AutoUpdaterService
{
    private readonly IUiPlatformServices _uiServices;
    private const string RepoUrl = "https://api.github.com/repos/AhmedElbehary-Dev/MarkdownConverter/releases/latest";

    public AutoUpdaterService(IUiPlatformServices uiServices)
    {
        _uiServices = uiServices;
    }

    public async Task CheckForUpdatesBackgroundAsync()
    {
        try
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("MarkdownConverter", "1.0"));
            
            var response = await client.GetAsync(RepoUrl);
            if (!response.IsSuccessStatusCode)
                return;

            var json = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(json);
            
            var root = document.RootElement;
            if (!root.TryGetProperty("tag_name", out var tagElement))
                return;

            var tagName = tagElement.GetString();
            if (string.IsNullOrWhiteSpace(tagName))
                return;

            var currentVersionText = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0.0.0.0";
            if (!Version.TryParse(currentVersionText, out var currentVersion))
                return;

            var cleanTag = tagName.TrimStart('v');
            if (!Version.TryParse(cleanTag, out var releaseVersion))
                return;

            if (releaseVersion <= currentVersion)
                return;

            // Newer version available. Match the release artifact contract exactly.
            if (!root.TryGetProperty("assets", out var assetsElement) || assetsElement.ValueKind != JsonValueKind.Array)
                return;

            string? targetExtension = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? ".exe" :
                RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ? ".deb" : null;

            if (targetExtension == null)
                return; // Unsupported OS for auto-update

            var targetAssetName = targetExtension == ".exe"
                ? "MarkdownConverter-Setup-x64.exe"
                : $"markdownconverter_{releaseVersion}_amd64.deb";
            var targetAsset = SelectReleaseAsset(assetsElement, targetAssetName);
            if (targetAsset is null)
                return;

            // Silently download the update in the background
            var fileName = $"MarkdownConverter_Update_{releaseVersion}_{Guid.NewGuid():N}{targetExtension}";
            var tempPath = Path.Join(Path.GetTempPath(), fileName);

            using var downloadResponse = await client.GetAsync(targetAsset.Value.DownloadUri);
            if (!downloadResponse.IsSuccessStatusCode)
                return;

            try
            {
                using var fs = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await downloadResponse.Content.CopyToAsync(fs);
            }
            catch
            {
                TryDeleteFile(tempPath);
                throw;
            }

            await using (var downloadedFile = File.OpenRead(tempPath))
            {
                var actualDigest = await SHA256.HashDataAsync(downloadedFile);
                if (!CryptographicOperations.FixedTimeEquals(actualDigest, targetAsset.Value.Sha256))
                {
                    Trace.TraceWarning("Update asset checksum did not match the GitHub release metadata.");
                    TryDeleteFile(tempPath);
                    return;
                }
            }

            // Prompt user that update is ready
            var promptResult = await _uiServices.ShowConfirmAsync("Update Ready", 
                $"Version {releaseVersion} of Nuvokitra has been downloaded.\n\nWould you like to close the application and install it now?");

            if (promptResult)
            {
                // Run the newly downloaded installer
                var startInfo = new ProcessStartInfo
                {
                    FileName = tempPath,
                    UseShellExecute = true
                };

                Process.Start(startInfo);
                Environment.Exit(0);
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or IOException or UnauthorizedAccessException)
        {
            // Fail silently since it's a background update task
        }
    }

    internal static (Uri DownloadUri, byte[] Sha256)? SelectReleaseAsset(JsonElement assets, string expectedName)
    {
        if (assets.ValueKind != JsonValueKind.Array)
            return null;

        foreach (var asset in assets.EnumerateArray())
        {
            if (!asset.TryGetProperty("name", out var nameElement)
                || !string.Equals(nameElement.GetString(), expectedName, StringComparison.Ordinal))
                continue;

            if (!asset.TryGetProperty("browser_download_url", out var urlElement)
                || !Uri.TryCreate(urlElement.GetString(), UriKind.Absolute, out var downloadUri)
                || downloadUri.Scheme != Uri.UriSchemeHttps
                || !string.Equals(downloadUri.Host, "github.com", StringComparison.OrdinalIgnoreCase)
                || !downloadUri.AbsolutePath.StartsWith(
                    "/AhmedElbehary-Dev/MarkdownConverter/releases/download/",
                    StringComparison.Ordinal))
                return null;

            if (!asset.TryGetProperty("digest", out var digestElement))
                return null;

            var digestText = digestElement.GetString();
            if (digestText is null || !digestText.StartsWith("sha256:", StringComparison.Ordinal))
                return null;

            byte[] digest;
            try
            {
                digest = Convert.FromHexString(digestText["sha256:".Length..]);
            }
            catch (FormatException)
            {
                return null;
            }

            if (digest.Length != SHA256.HashSizeInBytes)
                return null;

            return (downloadUri, digest);
        }

        return null;
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning($"Failed to remove rejected update asset: {ex.Message}");
        }
    }
}
