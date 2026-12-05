using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using MarkdownConverter.Models;

namespace MarkdownConverter.Services
{
    public class QuickPasteStorageService
    {
        private static readonly SemaphoreSlim IndexGate = new(1, 1);
        private readonly string _storageDir;
        private readonly string _indexPath;
        private List<QuickPasteEntry> _cache = new();

        public QuickPasteStorageService()
            : this(Path.Join(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "MarkdownConverterPro", "QuickPaste"))
        {
        }

        public QuickPasteStorageService(string storageDir)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(storageDir);
            _storageDir = Path.GetFullPath(storageDir);
            _indexPath = Path.Join(_storageDir, "index.json");
        }

        public string StorageDirectory => _storageDir;

        public string? GetFilePath(string id)
        {
            var entry = _cache.FirstOrDefault(candidate => candidate.Id == id);
            return entry is null ? null : GetEntryPath(entry.FileName);
        }

        public async Task<List<QuickPasteEntry>> LoadHistoryAsync()
        {
            await IndexGate.WaitAsync().ConfigureAwait(false);
            try
            {
                _cache = await LoadHistoryCoreAsync().ConfigureAwait(false);
                return _cache.Select(Clone).ToList();
            }
            finally
            {
                IndexGate.Release();
            }
        }

        public async Task<QuickPasteEntry> SaveAsync(string title, string markdownContent)
        {
            ArgumentNullException.ThrowIfNull(markdownContent);
            title = string.IsNullOrWhiteSpace(title) ? ExtractTitle(markdownContent) : title.Trim();
            var safeTitle = SanitizeFileName(title);
            var id = Guid.NewGuid().ToString("N");
            var fileName = $"{safeTitle}_{DateTime.UtcNow:yyyyMMdd_HHmmss_fffffff}_{id[..8]}.md";
            var filePath = GetEntryPath(fileName);
            var tempPath = NewTempPath(filePath);

            await IndexGate.WaitAsync().ConfigureAwait(false);
            try
            {
                var entries = await LoadHistoryCoreAsync().ConfigureAwait(false);
                Directory.CreateDirectory(_storageDir);
                await File.WriteAllTextAsync(tempPath, markdownContent).ConfigureAwait(false);
                File.Move(tempPath, filePath);

                var entry = new QuickPasteEntry
                {
                    Id = id,
                    Title = title,
                    FileName = fileName,
                    CreatedAt = DateTime.UtcNow,
                    FileSizeBytes = new FileInfo(filePath).Length,
                    FileExists = true
                };
                entries.Insert(0, entry);
                try
                {
                    await SaveIndexCoreAsync(entries).ConfigureAwait(false);
                }
                catch
                {
                    TryDelete(filePath);
                    throw;
                }

                _cache = entries;
                return Clone(entry);
            }
            finally
            {
                TryDelete(tempPath);
                IndexGate.Release();
            }
        }

        public async Task UpdateAsync(string id, string title, string markdownContent)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            ArgumentNullException.ThrowIfNull(markdownContent);
            await IndexGate.WaitAsync().ConfigureAwait(false);
            try
            {
                var entries = await LoadHistoryCoreAsync().ConfigureAwait(false);
                var entry = entries.FirstOrDefault(e => e.Id == id)
                    ?? throw new KeyNotFoundException("The saved note no longer exists in history.");
                var filePath = GetEntryPath(entry.FileName);
                if (!File.Exists(filePath))
                    throw new FileNotFoundException("The saved note file is missing.", filePath);

                var tempPath = NewTempPath(filePath);
                try
                {
                    await File.WriteAllTextAsync(tempPath, markdownContent).ConfigureAwait(false);
                    File.Move(tempPath, filePath, overwrite: true);
                    entry.Title = string.IsNullOrWhiteSpace(title) ? ExtractTitle(markdownContent) : title.Trim();
                    entry.FileSizeBytes = new FileInfo(filePath).Length;
                    await SaveIndexCoreAsync(entries).ConfigureAwait(false);
                    _cache = entries;
                }
                finally
                {
                    TryDelete(tempPath);
                }
            }
            finally
            {
                IndexGate.Release();
            }
        }

        public async Task MarkExportedAsync(string id, string format)
        {
            await IndexGate.WaitAsync().ConfigureAwait(false);
            try
            {
                var entries = await LoadHistoryCoreAsync().ConfigureAwait(false);
                var entry = entries.FirstOrDefault(e => e.Id == id)
                    ?? throw new KeyNotFoundException("The saved note no longer exists in history.");
                entry.LastExportedAt = DateTime.UtcNow;
                entry.LastExportFormat = format;
                await SaveIndexCoreAsync(entries).ConfigureAwait(false);
                _cache = entries;
            }
            finally
            {
                IndexGate.Release();
            }
        }

        public async Task<string?> LoadContentAsync(string id)
        {
            await IndexGate.WaitAsync().ConfigureAwait(false);
            try
            {
                var entries = await LoadHistoryCoreAsync().ConfigureAwait(false);
                var entry = entries.FirstOrDefault(e => e.Id == id);
                if (entry is null)
                    return null;
                var path = GetEntryPath(entry.FileName);
                if (!File.Exists(path))
                    return null;
                _cache = entries;
                return await File.ReadAllTextAsync(path).ConfigureAwait(false);
            }
            finally
            {
                IndexGate.Release();
            }
        }

        public async Task DeleteAsync(string id)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(id);
            await IndexGate.WaitAsync().ConfigureAwait(false);
            try
            {
                var entries = await LoadHistoryCoreAsync().ConfigureAwait(false);
                var entry = entries.FirstOrDefault(e => e.Id == id);
                if (entry is null)
                    return;
                entries.Remove(entry);
                await SaveIndexCoreAsync(entries).ConfigureAwait(false);
                _cache = entries;
                var path = GetEntryPath(entry.FileName);
                if (File.Exists(path))
                    File.Delete(path);
            }
            finally
            {
                IndexGate.Release();
            }
        }

        private async Task<List<QuickPasteEntry>> LoadHistoryCoreAsync()
        {
            if (!File.Exists(_indexPath))
                return new List<QuickPasteEntry>();

            try
            {
                var json = await File.ReadAllTextAsync(_indexPath).ConfigureAwait(false);
                var entries = JsonSerializer.Deserialize<List<QuickPasteEntry>>(json)
                    ?? throw new InvalidDataException("The Quick Paste index contains no valid list.");
                var ids = new HashSet<string>(StringComparer.Ordinal);
                var files = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var entry in entries)
                {
                    if (entry is null || string.IsNullOrWhiteSpace(entry.Id)
                        || entry.Title is null
                        || string.IsNullOrWhiteSpace(entry.FileName)
                        || !ids.Add(entry.Id) || !files.Add(entry.FileName))
                        throw new InvalidDataException("The Quick Paste index contains an invalid or duplicate entry.");
                    var path = GetEntryPath(entry.FileName);
                    entry.FileExists = File.Exists(path);
                }
                return entries;
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "The Quick Paste index is corrupted. It was left unchanged to protect saved notes.", ex);
            }
        }

        private async Task SaveIndexCoreAsync(List<QuickPasteEntry> entries)
        {
            Directory.CreateDirectory(_storageDir);
            var tempPath = NewTempPath(_indexPath);
            try
            {
                var json = JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(tempPath, json).ConfigureAwait(false);
                File.Move(tempPath, _indexPath, overwrite: true);
            }
            finally
            {
                TryDelete(tempPath);
            }
        }

        private string GetEntryPath(string fileName)
        {
            if (Path.IsPathRooted(fileName) || !string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal))
                throw new InvalidDataException("A Quick Paste index entry contains an unsafe file name.");
            var path = Path.GetFullPath(Path.Join(_storageDir, fileName));
            var relative = Path.GetRelativePath(_storageDir, path);
            if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
                throw new InvalidDataException("A Quick Paste index entry points outside its storage folder.");
            return path;
        }

        private static string SanitizeFileName(string title)
        {
            var invalid = Path.GetInvalidFileNameChars().ToHashSet();
            var safe = new string(title.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim().TrimEnd('.', ' ');
            if (safe.Length > 120) safe = safe[..120].TrimEnd('.', ' ');
            return string.IsNullOrWhiteSpace(safe) ? "Untitled" : safe;
        }

        private static string NewTempPath(string targetPath) => targetPath + "." + Guid.NewGuid().ToString("N") + ".tmp";

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path)) File.Delete(path);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static QuickPasteEntry Clone(QuickPasteEntry entry) => new()
        {
            Id = entry.Id,
            Title = entry.Title,
            FileName = entry.FileName,
            CreatedAt = entry.CreatedAt,
            LastExportedAt = entry.LastExportedAt,
            LastExportFormat = entry.LastExportFormat,
            FileSizeBytes = entry.FileSizeBytes,
            FileExists = entry.FileExists
        };

        public string ExtractTitle(string content)
        {
            if (string.IsNullOrWhiteSpace(content)) return "Untitled";
            var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var title = lines.FirstOrDefault(l => l.StartsWith("# "))?.Substring(2).Trim()
                      ?? lines.FirstOrDefault(l => !string.IsNullOrWhiteSpace(l))?.Trim()
                      ?? "Untitled";
            if (title.Length > 50) title = title.Substring(0, 50) + "...";
            return title;
        }
    }
}
