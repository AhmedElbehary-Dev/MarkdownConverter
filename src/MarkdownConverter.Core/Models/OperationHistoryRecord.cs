using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;

namespace MarkdownConverter.Models;

public sealed class OperationHistoryRecord
{
    public string OperationId { get; set; } = Guid.NewGuid().ToString("N");
    public string Tool { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public List<string> FileNames { get; set; } = new();
    public string? OutputPath { get; set; }
    public DateTime CompletedAtUtc { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Succeeded";
    public string? QuickPasteEntryId { get; set; }

    [JsonIgnore]
    public bool OutputExists => string.IsNullOrWhiteSpace(OutputPath)
        ? false
        : File.Exists(OutputPath);

    [JsonIgnore]
    public bool OutputMissing => !string.IsNullOrWhiteSpace(OutputPath) && !OutputExists;

    [JsonIgnore]
    public string FileNamesDisplay => string.Join(", ", FileNames);
}
