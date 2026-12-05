using MarkdownConverter.Converters;
using MarkdownConverter.Desktop;
using MarkdownConverter.Desktop.UI;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Platform;
using MarkdownConverter.Services;
using MarkdownConverter.Models;
using MarkdownConverter.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;

namespace MarkdownConverter.Tests;

internal static class Program
{
    private static readonly List<string> Failures = [];

    public static async Task<int> Main()
    {
        await RunAsync(nameof(IsValidMarkdownFile_AcceptsMdAndMarkdown), IsValidMarkdownFile_AcceptsMdAndMarkdown);
        await RunAsync(nameof(TrySetSelectedMarkdownPathFromDrop_RejectsUnsupportedFile), TrySetSelectedMarkdownPathFromDrop_RejectsUnsupportedFile);
        await RunAsync(nameof(OutputPath_UpdatesWithFormatAndFolder), OutputPath_UpdatesWithFormatAndFolder);
        await RunAsync(nameof(CopyOutputCommand_CopiesPathAndShowsToast), CopyOutputCommand_CopiesPathAndShowsToast);
        await RunAsync(nameof(ClearCommand_ResetsExpectedFields), ClearCommand_ResetsExpectedFields);
        await RunAsync(nameof(ConvertCommand_OverwriteProtectionBlocksConversion), ConvertCommand_OverwriteProtectionBlocksConversion);
        await RunAsync(nameof(ConvertCommand_XlsxConversion_SucceedsAndWritesFile), ConvertCommand_XlsxConversion_SucceedsAndWritesFile);
        await RunAsync(nameof(ConvertCommand_PdfConversion_ProducesFileOrDependencyError), ConvertCommand_PdfConversion_ProducesFileOrDependencyError);
        await RunAsync(nameof(Render_DeepEmphasisDelimiters_DoesNotThrowDepthLimit), Render_DeepEmphasisDelimiters_DoesNotThrowDepthLimit);
        await RunAsync(nameof(BaselineScaffold_FoldersExist), BaselineScaffold_FoldersExist);
        await RunAsync(nameof(WorkspaceNavigationState_PreservesHistoryAndIgnoresRepeatedRoute), WorkspaceNavigationState_PreservesHistoryAndIgnoresRepeatedRoute);
        await RunAsync(nameof(WorkspaceNavigationState_TruncatesForwardHistoryAfterBranch), WorkspaceNavigationState_TruncatesForwardHistoryAfterBranch);
        await RunAsync(nameof(ActiveOperationGuard_BlocksExitWhileWorkIsActive), ActiveOperationGuard_BlocksExitWhileWorkIsActive);
        await RunAsync(nameof(ActiveOperationGuard_AllowsExitWhenIdle), ActiveOperationGuard_AllowsExitWhenIdle);
        await RunAsync(nameof(ThumbnailOwnership_DisposesRemovedItemsAndPreservesMovedItems), ThumbnailOwnership_DisposesRemovedItemsAndPreservesMovedItems);
        await RunAsync(nameof(ImageToPdf_MoveItemPreservesDuplicatePathIdentity), ImageToPdf_MoveItemPreservesDuplicatePathIdentity);
        await RunAsync(nameof(PdfEditor_BusyStateDisablesPageActionsAndReload), PdfEditor_BusyStateDisablesPageActionsAndReload);
        await RunAsync(nameof(AutoUpdater_SelectReleaseAssetRequiresExactNameAndDigest), AutoUpdater_SelectReleaseAssetRequiresExactNameAndDigest);
        await RunAsync(nameof(QuickPasteStorage_SaveLoadUpdateExportDeleteAndRestart), QuickPasteStorage_SaveLoadUpdateExportDeleteAndRestart);
        await RunAsync(nameof(QuickPasteStorage_StaleEntriesRemainRemovableAndCorruptionIsPreserved), QuickPasteStorage_StaleEntriesRemainRemovableAndCorruptionIsPreserved);
        await RunAsync(nameof(QuickPasteStorage_RejectsUnsafeIndexedPaths), QuickPasteStorage_RejectsUnsafeIndexedPaths);
        await RunAsync(nameof(QuickPasteViewModel_SelectionDoesNotChangeLoadedDocumentIdentity), QuickPasteViewModel_SelectionDoesNotChangeLoadedDocumentIdentity);
        await RunAsync(nameof(QuickPasteViewModel_SaveFailureStopsSaveAndExport), QuickPasteViewModel_SaveFailureStopsSaveAndExport);
        await RunAsync(nameof(QuickPasteViewModel_SaveAndExportRefreshesHistoryWithoutOverwriting), QuickPasteViewModel_SaveAndExportRefreshesHistoryWithoutOverwriting);
        await RunAsync(nameof(QuickPasteViewModel_DeleteConfirmsAndCanRemoveStaleNotes), QuickPasteViewModel_DeleteConfirmsAndCanRemoveStaleNotes);
        await RunAsync(nameof(OperationHistory_PersistsAndRemovalNeverDeletesOutput), OperationHistory_PersistsAndRemovalNeverDeletesOutput);
        await RunAsync(nameof(HistoryViewModel_SearchToolFilterAndMissingRecords), HistoryViewModel_SearchToolFilterAndMissingRecords);
        await RunAsync(nameof(OperationHistory_RecordsMarkdownBatchPerSuccessfulFile), OperationHistory_RecordsMarkdownBatchPerSuccessfulFile);
        await RunAsync(nameof(OperationHistory_RecordsImagePdfCompressorAndEditorSuccess), OperationHistory_RecordsImagePdfCompressorAndEditorSuccess);

        Console.WriteLine();
        if (Failures.Any())
        {
            Console.WriteLine($"FAILED ({Failures.Count}):");
            foreach (var failure in Failures)
            {
                Console.WriteLine($"- {failure}");
            }

            return 1;
        }

        Console.WriteLine("All test harness checks passed.");
        return 0;
    }

    private static async Task RunAsync(string name, Func<Task> test)
    {
        try
        {
            await test();
            Console.WriteLine($"PASS {name}");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Failures.Add($"{name}: {ex.Message}");
            Console.WriteLine($"FAIL {name}");
        }
    }

    private static Task IsValidMarkdownFile_AcceptsMdAndMarkdown()
    {
        var vm = CreateViewModel(out _);

        Assert(vm.IsValidMarkdownFile("sample.md"), "Expected .md to be valid.");
        Assert(vm.IsValidMarkdownFile("sample.markdown"), "Expected .markdown to be valid.");
        Assert(!vm.IsValidMarkdownFile("sample.txt"), "Expected .txt to be invalid.");

        return Task.CompletedTask;
    }

    private static Task TrySetSelectedMarkdownPathFromDrop_RejectsUnsupportedFile()
    {
        var vm = CreateViewModel(out _);

        var ok = vm.TrySetSelectedMarkdownPathFromDrop("sample.txt");

        Assert(!ok, "Unsupported file should be rejected.");
        Assert(vm.StatusText == "Unsupported file type.", "StatusText should match current behavior.");
        Assert(vm.StatusKind == StatusKind.Error, "StatusKind should be Error.");
        Assert(vm.IsToastVisible, "Toast should be visible.");
        Assert(vm.ToastMessage == "Only .md or .markdown files are supported.", "Toast message should match.");

        return Task.CompletedTask;
    }

    private static Task OutputPath_UpdatesWithFormatAndFolder()
    {
        var vm = CreateViewModel(out _);

        vm.SetSelectedMarkdownPath("/tmp/input/sample.md");
        vm.OutputFolder = "/tmp/output";

        Assert(vm.OutputFilePath.EndsWith(Path.Join("output", "sample.pdf"), StringComparison.Ordinal),
            "Default output format should be PDF.");

        vm.SelectedFormat = vm.Formats.First(f => f.Extension == "xlsx").Value;

        Assert(vm.OutputFilePath.EndsWith(Path.Join("output", "sample.xlsx"), StringComparison.Ordinal),
            "Output path should update with selected format.");

        return Task.CompletedTask;
    }

    private static Task CopyOutputCommand_CopiesPathAndShowsToast()
    {
        var vm = CreateViewModel(out var ui);

        vm.OutputFolder = "/tmp";
        vm.SetSelectedMarkdownPath("/tmp/input.md");
        vm.CopyOutputCommand.Execute(null);

        Assert(ui.ClipboardText == vm.OutputFilePath, "Clipboard should receive output file path.");
        Assert(vm.ToastMessage == "Output path copied.", "Success toast text should match.");
        Assert(vm.ToastKind == ToastKind.Success, "Toast kind should be success.");

        return Task.CompletedTask;
    }

    private static Task ClearCommand_ResetsExpectedFields()
    {
        var vm = CreateViewModel(out _);
        vm.OutputFolder = "/tmp";
        vm.SetSelectedMarkdownPath("/tmp/input.md");
        vm.TrySetSelectedMarkdownPathFromDrop("/tmp/input.md");

        vm.ClearCommand.Execute(null);

        Assert(vm.SelectedMarkdownPath == string.Empty, "SelectedMarkdownPath should clear.");
        Assert(vm.OutputFilePath == string.Empty, "OutputFilePath should clear.");
        Assert(Math.Abs(vm.Progress - 0) < 1e-6, "Progress should reset.");
        Assert(vm.StatusText == "Ready", "StatusText should reset.");
        Assert(vm.StatusKind == StatusKind.Neutral, "StatusKind should reset.");

        return Task.CompletedTask;
    }

    private static Task ConvertCommand_OverwriteProtectionBlocksConversion()
    {
        using var tempDir = new TempDir();
        var inputPath = Path.Join(tempDir.Path, "input.md");
        var outputPath = Path.Join(tempDir.Path, "input.xlsx");
        File.WriteAllText(inputPath, "# Title");
        File.WriteAllText(outputPath, "existing");

        var vm = CreateViewModel(out _);
        vm.SetSelectedMarkdownPath(inputPath);
        vm.OutputFolder = tempDir.Path;
        vm.SelectedFormat = vm.Formats.First(f => f.Extension == "xlsx").Value;
        vm.OverwriteIfExists = false;

        vm.ConvertCommand.Execute(null);

        Assert(vm.StatusText == "Output file already exists.", "Overwrite protection message should match.");
        Assert(vm.StatusKind == StatusKind.Error, "StatusKind should be Error.");
        Assert(!vm.IsBusy, "ViewModel should not remain busy.");

        return Task.CompletedTask;
    }

    private static async Task ConvertCommand_XlsxConversion_SucceedsAndWritesFile()
    {
        using var tempDir = new TempDir();
        var inputPath = Path.Join(tempDir.Path, "input.md");
        File.WriteAllText(inputPath, "# Title\n\n| A | B |\n|---|---|\n| 1 | 2 |\n");

        var vm = CreateViewModel(out _);
        vm.SetSelectedMarkdownPath(inputPath);
        vm.OutputFolder = tempDir.Path;
        vm.SelectedFormat = vm.Formats.First(f => f.Extension == "xlsx").Value;
        vm.OpenAfterConvert = false;
        vm.OverwriteIfExists = true;

        vm.ConvertCommand.Execute(null);

        await WaitForAsync(() => !vm.IsBusy, TimeSpan.FromSeconds(20));

        Assert(vm.StatusText == "Complete", "Successful conversion should set Complete.");
        Assert(vm.StatusKind == StatusKind.Success, "StatusKind should be Success.");
        Assert(File.Exists(vm.OutputFilePath), "Output file should exist.");
    }

    private static async Task ConvertCommand_PdfConversion_ProducesFileOrDependencyError()
    {
        using var tempDir = new TempDir();
        var inputPath = Path.Join(tempDir.Path, "input.md");
        File.WriteAllText(inputPath, "# Title\n\nHello PDF.\n");

        var vm = CreateViewModel(out var ui);
        vm.SetSelectedMarkdownPath(inputPath);
        vm.OutputFolder = tempDir.Path;
        vm.SelectedFormat = vm.Formats.First(f => f.Extension == "pdf").Value;
        vm.OpenAfterConvert = false;
        vm.OverwriteIfExists = true;

        vm.ConvertCommand.Execute(null);

        await WaitForAsync(() => !vm.IsBusy, TimeSpan.FromSeconds(20));

        if (File.Exists(vm.OutputFilePath))
        {
            Assert(vm.StatusKind == StatusKind.Success, "PDF success should set StatusKind=Success.");
            return;
        }

        if (HasAnyCommand(["google-chrome", "google-chrome-stable", "chromium-browser", "chromium", "msedge", "microsoft-edge"]))
        {
            if (ui.Dialogs.Count > 0)
            {
                Console.WriteLine($"PDF fallback error: {ui.Dialogs[^1].Message.Replace(Environment.NewLine, " | ")}");
            }
            throw new InvalidOperationException("Expected PDF conversion to succeed because a Chromium-based browser is available on PATH.");
        }

        Assert(vm.StatusKind == StatusKind.Error, "PDF failure should surface an error state.");
        Assert(ui.Dialogs.Count > 0, "PDF failure should show an error dialog.");
        var message = ui.Dialogs[^1].Message;
        Assert(message.Contains("wkhtmltopdf", StringComparison.OrdinalIgnoreCase)
            || message.Contains("wkhtmltox", StringComparison.OrdinalIgnoreCase),
            "PDF dependency errors should mention wkhtmltopdf/wkhtmltox.");
    }

    private static Task Render_DeepEmphasisDelimiters_DoesNotThrowDepthLimit()
    {
        // Default Markdig depth is 128; unresolved * / _ delimiter chains exceed it during HTML render.
        var deepRuns = new string('*', 180) + "nested" + new string('*', 180);
        var alternating = string.Concat(Enumerable.Repeat("*_", 100)) + "alt" + string.Concat(Enumerable.Repeat("_*", 100));
        var renderer = new MarkdownToHtmlRenderer();

        var htmlRuns = renderer.Render(deepRuns);
        var htmlAlt = renderer.Render(alternating);

        Assert(!string.IsNullOrWhiteSpace(htmlRuns), "HTML output should not be empty for long runs.");
        Assert(htmlRuns.Contains("nested", StringComparison.Ordinal), "Sanitized content should still appear in HTML.");
        Assert(!string.IsNullOrWhiteSpace(htmlAlt), "HTML output should not be empty for alternating delimiters.");
        Assert(htmlAlt.Contains("alt", StringComparison.Ordinal), "Alternating-delimiter content should still appear in HTML.");

        return Task.CompletedTask;
    }

    private static Task BaselineScaffold_FoldersExist()
    {
        var root = FindRepoRoot();
        Assert(Directory.Exists(Path.Join(root, "tests", "Baselines")), "tests/Baselines should exist.");
        Assert(Directory.Exists(Path.Join(root, "tests", "Fixtures")), "tests/Fixtures should exist.");
        Assert(File.Exists(Path.Join(root, "tests", "Baselines", "README.md")), "Baseline README scaffold should exist.");
        return Task.CompletedTask;
    }

    private static Task WorkspaceNavigationState_PreservesHistoryAndIgnoresRepeatedRoute()
    {
        var navigation = new WorkspaceNavigationState();
        Assert(navigation.Navigate("overview"), "First route should be recorded.");
        Assert(!navigation.Navigate("overview"), "Repeated current route should be idempotent.");
        Assert(navigation.Navigate("markdown"), "A different route should be recorded.");
        Assert(navigation.Navigate("quickpaste"), "A later route should be recorded.");
        Assert(navigation.CanGoBack, "Back should be available after multiple routes.");
        Assert(navigation.GoBack(), "Back should move to the previous route.");
        Assert(navigation.CurrentRoute == "markdown", "Back should restore the previous route.");
        Assert(navigation.History.Count == 3, "Back should preserve forward navigation history.");
        return Task.CompletedTask;
    }

    private static Task WorkspaceNavigationState_TruncatesForwardHistoryAfterBranch()
    {
        var navigation = new WorkspaceNavigationState();
        navigation.Navigate("overview");
        navigation.Navigate("markdown");
        navigation.Navigate("quickpaste");
        navigation.GoBack();
        Assert(navigation.Navigate("imagepdf"), "A new route should be accepted after Back.");
        Assert(navigation.History.SequenceEqual(new[] { "overview", "markdown", "imagepdf" }),
            "Navigating from an earlier route should discard the old forward branch.");
        Assert(navigation.CurrentRoute == "imagepdf", "The branched route should be current.");
        return Task.CompletedTask;
    }

    private static Task ActiveOperationGuard_BlocksExitWhileWorkIsActive()
    {
        IActiveOperationState[] operations =
        [
            new FakeOperationState(false),
            new FakeOperationState(true),
            new FakeOperationState(false)
        ];

        Assert(!ActiveOperationGuard.CanExit(operations), "Exit should be blocked while any hosted operation is active.");
        return Task.CompletedTask;
    }

    private static Task ActiveOperationGuard_AllowsExitWhenIdle()
    {
        IActiveOperationState[] operations =
        [new FakeOperationState(false), new FakeOperationState(false)];

        Assert(ActiveOperationGuard.CanExit(operations), "Exit should be allowed when every hosted operation is idle.");
        return Task.CompletedTask;
    }

    private static Task ThumbnailOwnership_DisposesRemovedItemsAndPreservesMovedItems()
    {
        var a = new ThumbnailOwner();
        var b = new ThumbnailOwner();
        var ownership = new ThumbnailOwnership<ThumbnailOwner>(
            item => item.Thumbnail,
            (item, resource) => item.Thumbnail = resource,
            item => new CountedResource(() => item.DisposedCount++));

        ownership.Reconcile([a, b]);
        Assert(a.Thumbnail is not null && b.Thumbnail is not null, "Added items should receive owned resources.");

        ownership.Reconcile([b, a]);
        Assert(a.DisposedCount == 0 && b.DisposedCount == 0, "Move notifications must retain resources.");

        ownership.Reconcile([]);
        Assert(a.DisposedCount == 1 && b.DisposedCount == 1, "Reset must dispose resources for removed items.");
        Assert(a.Thumbnail is null && b.Thumbnail is null, "Removed items should release resource references.");

        ownership.Reconcile([a]);
        ownership.Dispose();
        Assert(a.DisposedCount == 2 && a.Thumbnail is null, "View disposal should release remaining resources.");
        return Task.CompletedTask;
    }

    private static Task ImageToPdf_MoveItemPreservesDuplicatePathIdentity()
    {
        var vm = new ImageToPdfViewModel(new ImageToPdfService(), new FakeUiPlatformServices());
        var first = new ImageItemViewModel("/tmp/duplicate.png");
        var second = new ImageItemViewModel("/tmp/duplicate.png");
        vm.Images.Add(first);
        vm.Images.Add(second);

        Assert(first.Id != second.Id, "Repeated paths must still have distinct drag identities.");
        vm.MoveItem(second, first);
        Assert(ReferenceEquals(vm.Images[0], second), "Reorder should move the selected item instance.");
        Assert(ReferenceEquals(vm.Images[1], first), "The other duplicate path must remain in place.");
        return Task.CompletedTask;
    }

    private static Task PdfEditor_BusyStateDisablesPageActionsAndReload()
    {
        var vm = new PdfEditorViewModel(new PdfEditorService(), new FakeUiPlatformServices());
        vm.IsLoading = true;
        Assert(!vm.BrowsePdfCommand.CanExecute(null), "Reload should be disabled while pages are loading.");
        Assert(!vm.ReverseOrderCommand.CanExecute(null), "Page actions should be disabled while pages are loading.");

        vm.IsLoading = false;
        Assert(vm.BrowsePdfCommand.CanExecute(null), "Reload should become available when loading ends.");
        return Task.CompletedTask;
    }

    private static Task AutoUpdater_SelectReleaseAssetRequiresExactNameAndDigest()
    {
        const string json = """
        {
          "assets": [
            { "name": "unrelated.exe", "browser_download_url": "https://github.com/AhmedElbehary-Dev/MarkdownConverter/releases/download/v2.2.0/unrelated.exe", "digest": "sha256:aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa" },
            { "name": "MarkdownConverter-Setup-x64.exe", "browser_download_url": "https://github.com/AhmedElbehary-Dev/MarkdownConverter/releases/download/v2.2.0/MarkdownConverter-Setup-x64.exe", "digest": "sha256:bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb" },
            { "name": "markdownconverter_2.2.0_amd64.deb", "browser_download_url": "https://github.com/AhmedElbehary-Dev/MarkdownConverter/releases/download/v2.2.0/markdownconverter_2.2.0_amd64.deb", "digest": "sha256:cccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccccc" }
          ]
        }
        """;
        using var document = JsonDocument.Parse(json);
        var assets = document.RootElement.GetProperty("assets");

        var selected = AutoUpdaterService.SelectReleaseAsset(assets, "MarkdownConverter-Setup-x64.exe");
        Assert(selected is not null, "The exact Windows installer should be selected.");
        var selectedAsset = selected ?? throw new InvalidOperationException("The expected installer was not selected.");
        Assert(selectedAsset.DownloadUri.AbsolutePath.EndsWith("MarkdownConverter-Setup-x64.exe", StringComparison.Ordinal),
            "An unrelated .exe must not be selected first.");
        Assert(selectedAsset.Sha256.SequenceEqual(Enumerable.Repeat((byte)0xBB, 32)),
            "The selected asset digest should come from release metadata.");
        Assert(AutoUpdaterService.SelectReleaseAsset(assets, "MarkdownConverter-Setup-x64.zip") is null,
            "An asset with a different name must not be selected.");
        return Task.CompletedTask;
    }

    private static async Task QuickPasteStorage_SaveLoadUpdateExportDeleteAndRestart()
    {
        using var temp = new TempDir();
        var storagePath = Path.Join(temp.Path, "QuickPaste");
        Directory.CreateDirectory(storagePath);
        await File.WriteAllTextAsync(Path.Join(storagePath, "legacy.md"), "# Legacy note\noriginal");
        var legacy = new QuickPasteEntry
        {
            Id = "legacy-id",
            Title = "Legacy note",
            FileName = "legacy.md",
            CreatedAt = DateTime.UtcNow.AddDays(-2),
            FileSizeBytes = 22
        };
        await File.WriteAllTextAsync(Path.Join(storagePath, "index.json"), System.Text.Json.JsonSerializer.Serialize(new[] { legacy }));
        var storage = new QuickPasteStorageService(storagePath);
        Assert((await storage.LoadHistoryAsync()).Single().Id == "legacy-id", "Existing Quick Paste index records must remain readable.");
        var first = await storage.SaveAsync("Repeated title", "# First\noriginal");
        var second = await storage.SaveAsync("Repeated title", "# Second\nother");

        Assert(first.Id != second.Id, "Saved notes must have independent IDs.");
        Assert(first.FileName != second.FileName, "Repeated titles saved at the same time must not collide.");
        Assert(await storage.LoadContentAsync(first.Id) == "# First\noriginal", "Load should return the saved note content.");

        await storage.UpdateAsync(first.Id, "Updated title", "# First\nupdated");
        await storage.MarkExportedAsync(first.Id, "xlsx");
        var restartedStorage = new QuickPasteStorageService(storagePath);
        var historyAfterRestart = await restartedStorage.LoadHistoryAsync();
        var reloaded = historyAfterRestart.Single(entry => entry.Id == first.Id);
        Assert(await restartedStorage.LoadContentAsync(first.Id) == "# First\nupdated", "Update must persist the replacement content.");
        Assert(reloaded.Title == "Updated title" && reloaded.LastExportFormat == "xlsx" && reloaded.LastExportedAt.HasValue,
            "Title and export metadata must survive a new service instance.");
        Assert(historyAfterRestart.Any(entry => entry.Id == "legacy-id"), "New writes must preserve existing note IDs and schema entries.");

        var notePath = restartedStorage.GetFilePath(first.Id)!;
        await restartedStorage.DeleteAsync(first.Id);
        Assert(!File.Exists(notePath), "Deleting a saved note must remove its note file.");
        Assert((await restartedStorage.LoadHistoryAsync()).All(entry => entry.Id != first.Id), "Deleted note must leave the index.");
    }

    private static async Task QuickPasteStorage_StaleEntriesRemainRemovableAndCorruptionIsPreserved()
    {
        using var temp = new TempDir();
        var storagePath = Path.Join(temp.Path, "QuickPaste");
        var storage = new QuickPasteStorageService(storagePath);
        var stale = await storage.SaveAsync("Stale", "# Stale");
        File.Delete(storage.GetFilePath(stale.Id)!);

        var rows = await new QuickPasteStorageService(storagePath).LoadHistoryAsync();
        var staleRow = rows.Single(entry => entry.Id == stale.Id);
        Assert(!staleRow.FileExists, "An indexed but absent note file must be marked missing.");
        Assert(await storage.LoadContentAsync(stale.Id) is null, "Missing note content must load as unavailable.");
        await storage.DeleteAsync(stale.Id);
        Assert((await storage.LoadHistoryAsync()).All(entry => entry.Id != stale.Id), "Stale index records must be deletable.");

        var corruptIndex = Path.Join(storagePath, "index.json");
        const string corrupt = "{ this is not valid json";
        await File.WriteAllTextAsync(corruptIndex, corrupt);
        await AssertThrowsAsync<InvalidDataException>(() => storage.LoadHistoryAsync());
        await AssertThrowsAsync<InvalidDataException>(() => storage.SaveAsync("Must not overwrite", "# data"));
        Assert(await File.ReadAllTextAsync(corruptIndex) == corrupt, "Corrupt index bytes must remain untouched after a failed save.");
        Assert(!Directory.EnumerateFiles(storagePath, "*.tmp").Any(), "Temporary files must be cleaned after a failed save.");
    }

    private static async Task QuickPasteStorage_RejectsUnsafeIndexedPaths()
    {
        using var temp = new TempDir();
        var storagePath = Path.Join(temp.Path, "QuickPaste");
        Directory.CreateDirectory(storagePath);
        var outside = Path.Join(temp.Path, "outside.md");
        await File.WriteAllTextAsync(outside, "preserve");
        var unsafeEntry = new QuickPasteEntry { Id = "unsafe", Title = "Unsafe", FileName = "..\\outside.md" };
        var index = Path.Join(storagePath, "index.json");
        var bytes = System.Text.Json.JsonSerializer.Serialize(new[] { unsafeEntry });
        await File.WriteAllTextAsync(index, bytes);

        await AssertThrowsAsync<InvalidDataException>(() => new QuickPasteStorageService(storagePath).LoadHistoryAsync());
        Assert(await File.ReadAllTextAsync(outside) == "preserve", "Index traversal must not access or alter files outside Quick Paste storage.");
        Assert(await File.ReadAllTextAsync(index) == bytes, "Unsafe index content must remain available for recovery.");
    }

    private static async Task QuickPasteViewModel_SelectionDoesNotChangeLoadedDocumentIdentity()
    {
        using var temp = new TempDir();
        var storage = new QuickPasteStorageService(Path.Join(temp.Path, "QuickPaste"));
        var first = await storage.SaveAsync("First", "# First\noriginal");
        var second = await storage.SaveAsync("Second", "# Second\nkeep");
        using var vm = new QuickPasteViewModel(new ConversionService(), new FakeUiPlatformServices(), storage);
        await vm.Initialization;

        await vm.LoadEntryByIdAsync(first.Id);
        vm.SelectedHistoryEntry = vm.History.Single(entry => entry.Id == second.Id);
        Assert(vm.LoadedEntryId == first.Id, "Selecting another row must not change the loaded document ID.");
        vm.MarkdownContent = "# First\nupdated";
        Assert(await vm.SaveAsync(), "The loaded note should save successfully.");
        Assert(await storage.LoadContentAsync(first.Id) == "# First\nupdated", "Save should update the document actually loaded in the editor.");
        Assert(await storage.LoadContentAsync(second.Id) == "# Second\nkeep", "Selecting another row must not overwrite that note.");

        vm.ClearEditorCommand.Execute(null);
        vm.SelectedHistoryEntry = vm.History.Single(entry => entry.Id == second.Id);
        vm.MarkdownContent = "# New note\nnew content";
        Assert(vm.LoadedEntryId is null && vm.Title == "New note",
            "Selecting a row without loading it must leave the editor as a new document and keep title auto-detection active.");
    }

    private static async Task QuickPasteViewModel_SaveFailureStopsSaveAndExport()
    {
        using var temp = new TempDir();
        var storagePath = Path.Join(temp.Path, "QuickPaste");
        Directory.CreateDirectory(storagePath);
        var indexPath = Path.Join(storagePath, "index.json");
        const string corrupt = "not-json";
        await File.WriteAllTextAsync(indexPath, corrupt);
        var ui = new FakeUiPlatformServices { NextOutputFolder = temp.Path };
        using var vm = new QuickPasteViewModel(new ConversionService(), ui, new QuickPasteStorageService(storagePath));
        await vm.Initialization;
        vm.Title = "Unsaved";
        vm.MarkdownContent = "# Unsaved\ncontent";

        await vm.SaveAndExportAsync();

        Assert(ui.PickOutputFolderCalls == 0, "Export must not begin or prompt after the note save failed.");
        Assert(await File.ReadAllTextAsync(indexPath) == corrupt, "The failed save must preserve the damaged index for recovery.");
        Assert(!Directory.EnumerateFiles(temp.Path, "Unsaved*.xlsx").Any(), "No export may be written after save failure.");
    }

    private static async Task QuickPasteViewModel_SaveAndExportRefreshesHistoryWithoutOverwriting()
    {
        using var temp = new TempDir();
        var storage = new QuickPasteStorageService(Path.Join(temp.Path, "QuickPaste"));
        var operationHistory = new OperationHistoryService(Path.Join(temp.Path, "OperationHistory"));
        var ui = new FakeUiPlatformServices { NextOutputFolder = temp.Path };
        using var vm = new QuickPasteViewModel(new ConversionService(), ui, storage, operationHistory);
        await vm.Initialization;
        var tempMarkdownBefore = Directory.GetFiles(Path.GetTempPath(), "Nuvokitra-QuickPaste-*.md").ToHashSet(StringComparer.OrdinalIgnoreCase);
        vm.Title = "Export note";
        vm.MarkdownContent = "# Export note\n\n|Name|Value|\n|---|---|\n|A|1|";
        vm.SelectedFormat = OutputFormat.Excel;

        await vm.SaveAndExportAsync();
        await vm.SaveAndExportAsync();

        var exports = Directory.GetFiles(temp.Path, "Export note*.xlsx");
        Assert(exports.Length == 2, "Repeated exports must use distinct paths and preserve previous output.");
        Assert(vm.History.Any(entry => entry.Id == vm.LoadedEntryId), "Quick Paste history should refresh after save and export.");
        var records = await operationHistory.LoadAsync();
        Assert(records.Count(record => record.Tool == "Quick Paste" && record.Action == "Export XLSX") == 2,
            "Only successful Quick Paste exports should be recorded.");
        Assert(records.Any(record => record.Tool == "Quick Paste" && record.Action == "Save")
            && records.Any(record => record.Tool == "Quick Paste" && record.Action == "Update"),
            "Successful Quick Paste saves and updates should be recorded.");
        Assert(Directory.GetFiles(Path.GetTempPath(), "Nuvokitra-QuickPaste-*.md")
            .All(path => tempMarkdownBefore.Contains(path)), "Save & Export temporary Markdown files must be cleaned up.");
    }

    private static async Task OperationHistory_PersistsAndRemovalNeverDeletesOutput()
    {
        using var temp = new TempDir();
        var output = Path.Join(temp.Path, "user-output.txt");
        await File.WriteAllTextAsync(output, "keep this user file");
        var service = new OperationHistoryService(Path.Join(temp.Path, "History"));
        var record = await service.RecordSuccessfulAsync("Markdown Converter", "Convert", ["note.md"], output);
        var restarted = new OperationHistoryService(service.StorageDirectory);
        Assert((await restarted.LoadAsync()).Single().OperationId == record.OperationId,
            "Activity records should persist across service instances.");
        await restarted.RemoveAsync(record.OperationId);
        Assert(File.Exists(output) && await File.ReadAllTextAsync(output) == "keep this user file",
            "Removing activity must never delete the user output.");
        Assert((await restarted.LoadAsync()).Count == 0, "Removing the operation should only remove the activity record.");
    }

    private static async Task HistoryViewModel_SearchToolFilterAndMissingRecords()
    {
        using var temp = new TempDir();
        var service = new OperationHistoryService(Path.Join(temp.Path, "History"));
        var output = Path.Join(temp.Path, "missing.pdf");
        await service.RecordSuccessfulAsync("PDF Editor", "Delete pages", ["source.pdf"], output);
        var existingOutput = Path.Join(temp.Path, "guide.docx");
        await File.WriteAllTextAsync(existingOutput, "output");
        await service.RecordSuccessfulAsync("Markdown Converter", "Convert", ["guide.md"], existingOutput);
        var storage = new QuickPasteStorageService(Path.Join(temp.Path, "QuickPaste"));
        var ui = new FakeUiPlatformServices();
        var vm = new HistoryViewModel(service, storage, ui, _ => Task.CompletedTask);
        await vm.Initialization;

        Assert(vm.Activity.Count == 2, "All Activity should contain both recorded tools.");
        Assert(vm.Activity[0].CompletedAtUtc >= vm.Activity[1].CompletedAtUtc, "Activity should be newest first.");
        Assert(vm.Activity.Any(record => record.OutputMissing), "Missing output files must be marked and retained.");
        var existingRecord = vm.Activity.Single(record => record.Tool == "Markdown Converter");
        await vm.OpenActivityAsync(existingRecord);
        vm.OpenFolder(existingRecord);
        Assert(ui.OpenedPaths.Contains(existingOutput) && ui.OpenedPaths.Contains(temp.Path),
            "Open output and output folder actions should use the recorded path.");
        vm.SelectedTool = "PDF Editor";
        vm.SearchQuery = "source.pdf";
        Assert(vm.Activity.Count == 1, "Tool filtering and search should combine.");
        var missing = vm.Activity.Single();
        Assert(!missing.OutputExists, "Missing output row should remain identifiable for removal.");
        await vm.RemoveActivityAsync(missing);
        Assert(File.Exists(output) == false, "The referenced missing file should remain missing.");
        Assert((await service.LoadAsync()).Count == 1, "Removing a missing-output record should only remove its index record.");

        var note = await storage.SaveAsync("History note", "# History note");
        vm.SearchQuery = string.Empty;
        vm.SelectedTool = "All tools";
        await vm.RefreshAsync();
        vm.ShowSavedNotesCommand.Execute(null);
        Assert(vm.ShowSavedNotes && vm.SavedNotes.Single().Id == note.Id,
            "Saved Notes should show existing Quick Paste records independently of activity.");
        var loadedId = string.Empty;
        var notesVm = new HistoryViewModel(service, storage, ui, id => { loadedId = id; return Task.CompletedTask; });
        await notesVm.Initialization;
        await notesVm.LoadNoteAsync((await storage.LoadHistoryAsync()).Single());
        Assert(loadedId == note.Id, "Saved Notes load action should navigate with the preserved note ID.");
    }

    private static async Task QuickPasteViewModel_DeleteConfirmsAndCanRemoveStaleNotes()
    {
        using var temp = new TempDir();
        var storage = new QuickPasteStorageService(Path.Join(temp.Path, "QuickPaste"));
        var note = await storage.SaveAsync("Stale note", "# Stale");
        File.Delete(storage.GetFilePath(note.Id)!);
        var ui = new FakeUiPlatformServices { NextConfirmResult = false };
        using var deleteVm = new QuickPasteViewModel(new ConversionService(), ui, storage);
        await deleteVm.Initialization;
        deleteVm.MarkdownContent = "# Keep editing";

        await deleteVm.DeleteEntryAsync(deleteVm.History.Single(entry => entry.Id == note.Id));
        Assert((await storage.LoadHistoryAsync()).Any(entry => entry.Id == note.Id), "Canceling the note confirmation must preserve its stale index record.");
        var pendingConfirmation = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        ui.PendingConfirmation = pendingConfirmation;
        var pendingDelete = deleteVm.DeleteEntryAsync(deleteVm.History.Single(entry => entry.Id == note.Id));
        Assert(deleteVm.IsBusy && !deleteVm.SaveCommand.CanExecute(null)
            && !deleteVm.LoadEntryCommand.CanExecute(deleteVm.History.Single(entry => entry.Id == note.Id)),
            "Delete confirmation should keep other Quick Paste operations disabled while pending.");
        pendingConfirmation.SetResult(true);
        await pendingDelete;
        Assert((await storage.LoadHistoryAsync()).All(entry => entry.Id != note.Id), "Confirmed deletion must remove a stale index record.");
        Assert(ui.Dialogs.Any(dialog => dialog.Message.Contains("Delete saved note?", StringComparison.Ordinal)),
            "Deleting a Quick Paste note must ask for explicit confirmation.");
    }

    private static async Task OperationHistory_RecordsMarkdownBatchPerSuccessfulFile()
    {
        using var temp = new TempDir();
        var input1 = Path.Join(temp.Path, "one.md");
        var input2 = Path.Join(temp.Path, "two.md");
        var output = Path.Join(temp.Path, "output");
        Directory.CreateDirectory(output);
        await File.WriteAllTextAsync(input1, "# One\n\n|Name|Value|\n|---|---|\n|A|1|");
        await File.WriteAllTextAsync(input2, "# Two\n\n|Name|Value|\n|---|---|\n|B|2|");
        var history = new OperationHistoryService(Path.Join(temp.Path, "History"));
        var ui = new FakeUiPlatformServices();
        using var vm = new MainViewModel(new ConversionService(), ui, history)
        {
            OutputFolder = output,
            SelectedFormat = OutputFormat.Excel,
            OpenAfterConvert = false
        };
        vm.SetSelectedMarkdownPaths([input1, input2]);
        vm.ConvertCommand.Execute(null);
        await WaitForAsync(() => !vm.IsBusy, TimeSpan.FromSeconds(60));

        var records = await history.LoadAsync();
        Assert(records.Count == 2, "Batch conversion must record each successful output independently.");
        Assert(records.All(record => record.Tool == "Markdown Converter" && record.Action == "Batch convert" && record.Status == "Succeeded"),
            "Batch records must identify the tool, action, and successful status.");
        Assert(records.SelectMany(record => record.FileNames).ToHashSet(StringComparer.Ordinal).SetEquals(["one.md", "two.md"]),
            "Batch records must preserve each converted filename.");
        Assert(records.All(record => record.OutputExists), "Only completed batch outputs should be logged.");
    }

    private static async Task OperationHistory_RecordsImagePdfCompressorAndEditorSuccess()
    {
        using var temp = new TempDir();
        var history = new OperationHistoryService(Path.Join(temp.Path, "History"));

        var imagePath = Path.Join(FindRepoRoot(), "src", "MarkdownConverter.Desktop", "Assets", "Branding", "generated", "app", "brand_mark-16.png");
        Assert(File.Exists(imagePath), "Test image fixture should exist.");
        var imageOutput = Path.Join(temp.Path, "images.pdf");
        var imageUi = new FakeUiPlatformServices { NextSavePdfPath = imageOutput };
        var imageVm = new ImageToPdfViewModel(new ImageToPdfService(), imageUi, history);
        imageVm.Images.Add(new ImageItemViewModel(imagePath));
        imageVm.CombineToPdfCommand.Execute(null);
        await WaitForAsync(() => !imageVm.IsProcessing, TimeSpan.FromSeconds(30));
        Assert(File.Exists(imageOutput), "Image to PDF should produce its selected output: " + imageVm.StatusText);

        var inputPdf = CreatePdf(Path.Join(temp.Path, "source.pdf"), 2);
        var compressorOutput = Path.Join(temp.Path, "compressed.pdf");
        var compressorUi = new FakeUiPlatformServices { NextSavePdfPath = compressorOutput };
        var compressorVm = new PdfCompressorViewModel(new PdfCompressorService(), compressorUi, history)
        {
            InputFilePath = inputPdf
        };
        compressorVm.CompressCommand.Execute(null);
        await WaitForAsync(() => !compressorVm.IsCompressing, TimeSpan.FromSeconds(90));
        Assert(compressorVm.HasResult, "PDF Compressor should complete before recording success: " + compressorVm.StatusText);

        var editorVm = new PdfEditorViewModel(new PdfEditorService(), new FakeUiPlatformServices(), history)
        {
            FilePath = inputPdf
        };
        editorVm.Pages.Add(new PdfPageViewModel(new PdfPageImage { PageNumber = 1, Width = 1, Height = 1 }));
        editorVm.Pages.Add(new PdfPageViewModel(new PdfPageImage { PageNumber = 2, Width = 1, Height = 1 }));
        editorVm.Pages[0].IsSelected = true;
        editorVm.DeleteSelectedPagesCommand.Execute(null);
        var editorOutput = Path.Join(temp.Path, "source_deleted_1.pdf");
        await WaitForAsync(() => !editorVm.IsExporting, TimeSpan.FromSeconds(30));
        Assert(File.Exists(editorOutput), "PDF Editor should produce its output: " + editorVm.StatusText);

        var records = await history.LoadAsync();
        Assert(records.Any(record => record.Tool == "Image to PDF" && record.OutputPath == imageOutput && record.Status == "Succeeded"),
            "Successful image combination must be recorded.");
        Assert(records.Any(record => record.Tool == "PDF Compressor" && record.OutputPath == compressorOutput && record.Status == "Succeeded"),
            "Successful compression must be recorded.");
        Assert(records.Any(record => record.Tool == "PDF Editor" && record.OutputPath == editorOutput && record.Status == "Succeeded"),
            "Successful editor export must be recorded.");
    }

    private static string CreatePdf(string path, int pages)
    {
        using var document = new PdfSharp.Pdf.PdfDocument();
        for (var i = 0; i < pages; i++) document.AddPage();
        document.Save(path);
        return path;
    }

    private static async Task AssertThrowsAsync<TException>(Func<Task> action) where TException : Exception
    {
        try { await action(); }
        catch (TException) { return; }
        throw new InvalidOperationException($"Expected {typeof(TException).Name}.");
    }

    private static MainViewModel CreateViewModel(out FakeUiPlatformServices ui)
    {
        ui = new FakeUiPlatformServices();
        return new MainViewModel(new ConversionService(), ui);
    }

    private sealed record FakeOperationState(bool IsOperationActive) : IActiveOperationState;

    private sealed class ThumbnailOwner
    {
        public IDisposable? Thumbnail { get; set; }
        public int DisposedCount { get; set; }
    }

    private sealed class CountedResource(Action dispose) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            dispose();
        }
    }

    private static async Task WaitForAsync(Func<bool> condition, TimeSpan timeout)
    {
        var start = DateTime.UtcNow;
        while (!condition())
        {
            if (DateTime.UtcNow - start > timeout)
            {
                throw new TimeoutException("Condition timed out.");
            }

            await Task.Delay(50);
        }
    }

    private static string FindRepoRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        for (var i = 0; i < 12 && current is not null; i++)
        {
            var candidate = current.FullName;
            if (File.Exists(Path.Join(candidate, "MarkdownConverter.sln")))
            {
                return candidate;
            }

            current = current.Parent;
        }

        // Fallback for local debugging if the above path walk misses.
        return Directory.GetCurrentDirectory();
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static bool HasAnyCommand(IEnumerable<string> commandNames)
    {
        var pathValue = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(pathValue))
        {
            return false;
        }

        var separator = OperatingSystem.IsWindows() ? ';' : ':';
        var pathDirs = pathValue.Split(separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var extensions = OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".EXE;.CMD;.BAT")
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            : [string.Empty];

        return commandNames.Any(command =>
            pathDirs.SelectMany(dir => extensions.Select(ext => Path.Join(dir, command + ext)))
                    .Any(File.Exists));
    }

    private sealed class FakeUiPlatformServices : IUiPlatformServices
    {
        private readonly List<FakeTimer> _timers = [];

        public string? ClipboardText { get; private set; }

        public string? NextMarkdownPath { get; set; }

        public string? NextOutputFolder { get; set; }

        public string? NextPdfPath { get; set; }

        public string[]? NextImagePaths { get; set; }

        public string? NextSavePdfPath { get; set; }

        public bool NextConfirmResult { get; set; } = true;

        public TaskCompletionSource<bool>? PendingConfirmation { get; set; }

        public int PickOutputFolderCalls { get; private set; }

        public List<(string Message, ToastKind Kind)> Dialogs { get; } = [];

        public List<string> OpenedPaths { get; } = [];

        public Task<string?> PickMarkdownFileAsync() => Task.FromResult(NextMarkdownPath);
        
        public Task<string[]?> PickMarkdownFilesAsync() => Task.FromResult(NextMarkdownPath is null ? null : new[] { NextMarkdownPath });

        public Task<string?> PickPdfFileAsync() => Task.FromResult(NextPdfPath);
        
        public Task<string[]?> PickImageFilesAsync() => Task.FromResult(NextImagePaths);
        
        public Task<string?> SavePdfFileAsync(string suggestedName) => Task.FromResult(NextSavePdfPath);

        public Task<string?> PickOutputFolderAsync(string? initialPath)
        {
            PickOutputFolderCalls++;
            return Task.FromResult(NextOutputFolder);
        }

        public void OpenPathWithShell(string path) => OpenedPaths.Add(path);

        public void SetClipboardText(string text) => ClipboardText = text;
        
        public Task<string?> GetClipboardTextAsync() => Task.FromResult(ClipboardText);

        public Task ShowMessageAsync(string message, ToastKind kind)
        {
            Dialogs.Add((message, kind));
            return Task.CompletedTask;
        }

        public Task<bool> ShowConfirmAsync(string title, string message)
        {
            Dialogs.Add((title + ": " + message, ToastKind.Neutral));
            return PendingConfirmation?.Task ?? Task.FromResult(NextConfirmResult);
        }

        public IUiTimer CreateTimer(TimeSpan interval, Action tick)
        {
            var timer = new FakeTimer(interval, tick);
            _timers.Add(timer);
            return timer;
        }

        public void PostToUi(Action action) => action();
    }

    private sealed class FakeTimer : IUiTimer
    {
        private readonly Action _tick;
        public FakeTimer(TimeSpan interval, Action tick)
        {
            _tick = tick;
            Interval = interval;
        }

        public TimeSpan Interval { get; }
        public bool IsRunning { get; private set; }

        public void Start() => IsRunning = true;
        public void Stop() => IsRunning = false;
        public void Dispose() => Stop();

        public void Fire()
        {
            _tick();
        }
    }

    private sealed class TempDir : IDisposable
    {
        public TempDir()
        {
            Path = System.IO.Path.Join(System.IO.Path.GetTempPath(), "MarkdownConverter.Tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Path))
                {
                    Directory.Delete(Path, recursive: true);
                }
            }
            catch (IOException ex) { Console.WriteLine($"Note: Cleanup failed (IOException): {ex.Message}"); }
            catch (UnauthorizedAccessException ex) { Console.WriteLine($"Note: Cleanup failed (UnauthorizedAccess): {ex.Message}"); }
        }
    }
}
