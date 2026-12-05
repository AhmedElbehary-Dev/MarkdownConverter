using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MarkdownConverter.Models;

namespace MarkdownConverter.Services;

public sealed class OperationHistoryService
{
    private static readonly SemaphoreSlim HistoryGate = new(1, 1);
    private readonly string _directory;
    private readonly string _indexPath;

    public OperationHistoryService()
        : this(Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MarkdownConverterPro", "History"))
    {
    }

    public OperationHistoryService(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = Path.GetFullPath(directory);
        _indexPath = Path.Join(_directory, "operations.json");
    }

    public string StorageDirectory => _directory;

    public async Task<IReadOnlyList<OperationHistoryRecord>> LoadAsync()
    {
        await HistoryGate.WaitAsync().ConfigureAwait(false);
        try
        {
            return (await LoadCoreAsync().ConfigureAwait(false))
                .OrderByDescending(record => record.CompletedAtUtc).Select(Clone).ToArray();
        }
        finally { HistoryGate.Release(); }
    }

    public async Task<OperationHistoryRecord> RecordSuccessfulAsync(
        string tool, string action, IEnumerable<string>? fileNames, string? outputPath, string? quickPasteEntryId = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tool);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);
        var record = new OperationHistoryRecord
        {
            Tool = tool,
            Action = action,
            FileNames = fileNames?.Where(name => !string.IsNullOrWhiteSpace(name)).ToList() ?? new(),
            OutputPath = string.IsNullOrWhiteSpace(outputPath) ? null : Path.GetFullPath(outputPath),
            CompletedAtUtc = DateTime.UtcNow,
            Status = "Succeeded",
            QuickPasteEntryId = quickPasteEntryId
        };

        await HistoryGate.WaitAsync().ConfigureAwait(false);
        try
        {
            var records = await LoadCoreAsync().ConfigureAwait(false);
            records.Add(record);
            await SaveCoreAsync(records).ConfigureAwait(false);
            return Clone(record);
        }
        finally { HistoryGate.Release(); }
    }

    public async Task RemoveAsync(string operationId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(operationId);
        await HistoryGate.WaitAsync().ConfigureAwait(false);
        try
        {
            var records = await LoadCoreAsync().ConfigureAwait(false);
            if (records.RemoveAll(record => record.OperationId == operationId) > 0)
                await SaveCoreAsync(records).ConfigureAwait(false);
        }
        finally { HistoryGate.Release(); }
    }

    private async Task<List<OperationHistoryRecord>> LoadCoreAsync()
    {
        if (!File.Exists(_indexPath)) return new();
        try
        {
            var json = await File.ReadAllTextAsync(_indexPath).ConfigureAwait(false);
            var records = JsonSerializer.Deserialize<List<OperationHistoryRecord>>(json)
                ?? throw new InvalidDataException("The operation history contains no valid record list.");
            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (var record in records)
            {
                if (record is null || string.IsNullOrWhiteSpace(record.OperationId)
                    || string.IsNullOrWhiteSpace(record.Tool) || string.IsNullOrWhiteSpace(record.Action)
                    || string.IsNullOrWhiteSpace(record.Status) || record.FileNames is null
                    || !ids.Add(record.OperationId))
                    throw new InvalidDataException("The operation history contains an invalid or duplicate record.");
            }
            return records;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("The operation history index is corrupted and was left unchanged.", ex);
        }
    }

    private async Task SaveCoreAsync(List<OperationHistoryRecord> records)
    {
        Directory.CreateDirectory(_directory);
        var tempPath = _indexPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var json = JsonSerializer.Serialize(records, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(tempPath, json).ConfigureAwait(false);
            File.Move(tempPath, _indexPath, overwrite: true);
        }
        finally
        {
            try { if (File.Exists(tempPath)) File.Delete(tempPath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private static OperationHistoryRecord Clone(OperationHistoryRecord record) => new()
    {
        OperationId = record.OperationId,
        Tool = record.Tool,
        Action = record.Action,
        FileNames = record.FileNames.ToList(),
        OutputPath = record.OutputPath,
        CompletedAtUtc = record.CompletedAtUtc,
        Status = record.Status,
        QuickPasteEntryId = record.QuickPasteEntryId
    };
}
