# MarkdownConverter V3 — feature parity matrix

Baseline is the current checkout at `bb1bea02e5cce74903c720127fb4ecad68492ec0`, including five pre-existing local Image-to-PDF changes. “Observed” means seen in owner-provided screenshots or confirmed in code; it does not claim a complete workflow test. The ten baseline harness checks are narrow and listed separately below.

| Existing behavior | Evidence in current app | Phase 0 verification | V3 route/control to preserve | Regression needed |
|---|---|---|---|---|
| Main Markdown converter window, version/status, About, PDF Editor and Quick Paste actions | Owner screenshot `2026-12-03_13h07_45.png`; live UI AX tree | Launch and empty state observed; no workflow automation. | Keep identity/version/status, nav and real About/PDF Editor/Quick Paste routes. | Startup, keyboard navigation, action routing, minimize/restore. |
| Input `.md` and `.markdown` validation | `MainViewModel.cs:306-421`; harness tests 1–2 | 2 targeted checks passed (accept extensions/reject unsupported file). | Browse/drop file list with validation and clear error. | Valid/invalid extension, multiple files, drag/drop, corrupt/unreadable input. |
| Single conversion and format selection | `MainViewModel.cs:62-91,526-583`; screenshot shows PDF choice | XLSX conversion and PDF conditional case passed, with limitations below. | Markdown Converter card/page, format selector PDF/DOCX/XLSX. | Verify actual PDF/DOCX/XLSX outputs independently and expected content/format. |
| Batch conversion | `MainViewModel.cs:128,333-361,526-669` | No dedicated batch test executed. | Multi-file input, per-file result/progress and output folder. | Mixed valid/invalid files, nested folder structure, same-name collisions, partial failure. |
| Output folder and computed output path | `MainViewModel.cs:204,444-467,703-735`; screenshot shows folder path | Output path changes with folder/format passed. | Output location control, displayed computed path, copy/open actions. | Unicode/special paths, missing permissions, path collisions, output is usable. |
| Overwrite protection | `MainViewModel.cs:542`; harness test 6 | Existing destination blocks conversion when overwrite disabled. | Preserve toggle, confirm/guard overwrite semantics. | Verify old bytes preserved on rejection/failure and intentional overwrite only. |
| Preserve directory structure | `MainViewModel.cs:228,616-669`; screenshot checkbox | No dedicated test executed. | Preserve-structure control, same relative paths. | Nested batch outputs and collision handling. |
| Open after conversion, copy output path, open output folder | `MainViewModel.cs:216,467-479`; screenshot controls | Fake clipboard command passed; actual shell-open not exercised. | Keep toggles and explicit commands. | Real clipboard and shell integration per OS; outputs open after completion. |
| Progress, status, toast/dialogs, Clear | `MainViewModel.cs`; screenshot; harness tests 4–5 | Copy-to-clipboard toast and Clear state passed; conversion progress not independently reviewed. | Reusable progress, status, toast, error and empty states. | Success/failure/cancel transitions; UI remains responsive. |
| Quick Paste clipboard/editor/save/export/search/history/load/delete | `QuickPasteViewModel.cs`, `QuickPasteStorageService.cs`, tray action; behavior described in README | No Quick Paste screen supplied or feature test run. | Keep Quick Paste route and tray behavior; retain current storage schema/path. | Clipboard integration, each CRUD/export flow, migration/old records, concurrency/corrupt index, cleanup. |
| PDF Editor page operations | `PdfEditorViewModel.cs:76-83`; owner screenshot `2026-12-03_13h07_51.png` shows empty state and controls | Empty state observed; no PDF loaded or edit output tested. | Preserve page thumbnails/selection plus delete, extract, reverse, replace, duplicate, insert blank. Provide an approved secondary route. | Synthetic multi-page fixture; each operation, boundaries, cancellation, output opens, source stays intact. |
| Image-to-PDF supported inputs/order/output | `ImageToPdfViewModel.cs`, `ImageToPdfService.cs`, picker `AvaloniaUiPlatformServices.cs:117-135` | No image workflow executed. Picker code shows PNG/JPG/JPEG/BMP/GIF/TIFF/TIF, not WebP. | Preserve formats, ordering, preview, save dialog; keep capability filter specific to this tool. | Each format, multi-image order, transparency/animation behavior, corrupted/large files. |
| Image-to-PDF local edits | Five dirty files add rotation/reorder UI/service behavior | Present in baseline build, but no dedicated tests; changes predate this task and remain untouched. | Integrate them explicitly; do not drop or overwrite user edits. | Rotation rendering/slider, reorder drag/drop, selection/multi-select, UI state and exported pages. |
| PDF compression presets, save-as and replace-original | `PdfCompressorViewModel.cs:95-106`; `PdfCompressorService.cs` | No compression executed. Ghostscript is absent on PATH; fallback path is available in code. | Keep presets, save-as, replace command and truthful tradeoffs. | Ghostscript available/unavailable, output opens, size/quality, text loss in raster fallback, failure-safe destination, cancellation/process cleanup. |
| Tray, hide-on-close, explicit Exit, minimized launch, Linux identity | `App.axaml`, `MainWindow.axaml.cs:217-255`, `Program.cs`, tray services | Code inspected only; no platform matrix/manual tray operation. | Preserve lifetime behavior and degrade when tray unavailable. | Windows/Linux/macOS where supported; close vs exit, launch minimized, unavailable tray/session. |
| Settings / update behavior | `AutoUpdaterService.cs`, `AboutWindow` | Static inspection only. Background check is triggered at window open. No update installer was launched. | Retain real settings/version/updater behavior; add owner-approved network disclosure and disable control. | Offline/no update, newer valid/invalid/wrong-platform asset, cancellation, digest/signature trust model, temp cleanup; never execute unverified artifact. |
| Metadata viewer/editor/cleaner/batch | No implementation found | Not available. | Add only after engine spike, fixture results, provenance decision and approval. Entry points reuse Viewer/Cleaner dashboard cards. | Read/write/delete per advertised tag/format, original hash unchanged, actual output verification, C2PA preservation, unsupported/missing engine, batch partial failure/cancel. |

## Harness results

Command: `dotnet run --project tests/MarkdownConverter.Tests/MarkdownConverter.Tests.csproj -c Release --no-build` — exit 0, 10 checks passed:

| Harness check | Result | What it establishes / limitation |
|---|---|---|
| `IsValidMarkdownFile_AcceptsMdAndMarkdown` | PASS | Extension validation. |
| `TrySetSelectedMarkdownPathFromDrop_RejectsUnsupportedFile` | PASS | Unsupported extension status/toast. |
| `OutputPath_UpdatesWithFormatAndFolder` | PASS | Computed extension/folder path. |
| `CopyOutputCommand_CopiesPathAndShowsToast` | PASS | Fake clipboard and toast state only. |
| `ClearCommand_ResetsExpectedFields` | PASS | Selected state reset. |
| `ConvertCommand_OverwriteProtectionBlocksConversion` | PASS | Existing output blocks when overwrite disabled. |
| `ConvertCommand_XlsxConversion_SucceedsAndWritesFile` | PASS | XLSX file exists; workbook is not reopened/content-validated. |
| `ConvertCommand_PdfConversion_ProducesFileOrDependencyError` | PASS | Either PDF file exists or expected missing-dependency error appears. Not proof PDF rendering succeeded. |
| `Render_DeepEmphasisDelimiters_DoesNotThrowDepthLimit` | PASS | Adversarial nesting fallback retains content. |
| `BaselineScaffold_FoldersExist` | PASS | Test folders/README exist; no regression behavior asserted. |

## Explicitly unverified

- Quick Paste workflows, PDF Editor operations with a loaded document, Image-to-PDF export, PDF compression, batch conversion semantics, real clipboard/shell integration, tray behavior, installer smoke tests, and Linux/macOS native UI.
- No screenshot of V3 exists; only current-app screenshots and the approved reference are evidence. The requested target-size 1536×1024/100% native capture is a later visual acceptance gate.
- There is no independent output reader/validator in the current harness, so a “PASS” on export does not establish fidelity, safe metadata behavior or rendering quality.
