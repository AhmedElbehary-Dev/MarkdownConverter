using MarkdownConverter.Converters;
using MarkdownConverter.Desktop;
using MarkdownConverter.Desktop.UI;
using MarkdownConverter.Desktop.Services;
using MarkdownConverter.Platform;
using MarkdownConverter.Services;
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

        public List<(string Message, ToastKind Kind)> Dialogs { get; } = [];

        public List<string> OpenedPaths { get; } = [];

        public Task<string?> PickMarkdownFileAsync() => Task.FromResult(NextMarkdownPath);
        
        public Task<string[]?> PickMarkdownFilesAsync() => Task.FromResult(NextMarkdownPath is null ? null : new[] { NextMarkdownPath });

        public Task<string?> PickPdfFileAsync() => Task.FromResult<string?>(null);
        
        public Task<string[]?> PickImageFilesAsync() => Task.FromResult<string[]?>(null);
        
        public Task<string?> SavePdfFileAsync(string suggestedName) => Task.FromResult<string?>(null);

        public Task<string?> PickOutputFolderAsync(string? initialPath) => Task.FromResult(NextOutputFolder);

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
            return Task.FromResult(true);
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
