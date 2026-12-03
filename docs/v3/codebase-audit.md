# MarkdownConverter V3 — codebase audit

Audit date: 2026-12-03 (client time). Scope: Phase 0, read-only product investigation.

## Checkout and environment

| Item | Observed |
|---|---|
| Branch / HEAD | `main`, `bb1bea02e5cce74903c720127fb4ecad68492ec0` (`origin/main`) |
| Worktree | Five pre-existing modified Image-to-PDF files; no edits made to them. Baseline build and test therefore include those local changes. |
| OS / runtime | Windows 11, build `10.0.26300`, `win-x64`; .NET SDK `10.0.401`, MSBuild `18.9.11`; .NET 10 runtimes `10.0.9` and `10.0.12`. |
| Repository instructions | No repository `AGENTS.md` found. User-provided instructions apply. |
| Solution | Core, Desktop, and console test harness. Root `MarkdownConverter.csproj` launcher is outside the solution and participates in release publishing. |
| Version | Root, Core, Desktop project files currently declare `2.1.1`. |
| Tool availability | `dotnet`, `git`, `tokenade`, `pdftoppm` found. `exiftool`, `gs`/`gswin64c`, and `wkhtmltopdf` not found on PATH. |

Relevant source: [root launcher](../../MarkdownConverter.csproj), [Core project](../../src/MarkdownConverter.Core/MarkdownConverter.Core.csproj), [Desktop project](../../src/MarkdownConverter.Desktop/MarkdownConverter.Desktop.csproj), [test harness](../../tests/MarkdownConverter.Tests/Program.cs), [.NET CI](../../.github/workflows/ci.yml), [release workflow](../../.github/workflows/release.yml).

## Architecture and current capabilities

- The root WinExe references Desktop and copies `src/MarkdownConverter.Desktop/runtimes/**` into its output. Keep this release path and output propagation intact.
- Core owns MVVM view models, conversion/export services, PDF services, and platform interfaces. Desktop owns Avalonia UI, dialogs, native platform services, tray integration, and separate tool windows. Core currently has no Avalonia package reference.
- Markdown conversion supports `.md` and `.markdown`, multiple selected files, drag/drop, PDF/DOCX/XLSX output, output folder selection, preserve-structure, overwrite protection, open-after-conversion, output-path copy/open, progress, statuses, and notifications. The main view model exposes batch conversion (`MainViewModel.cs:128,333-361,526-669`).
- Quick Paste is a separate window and tray action. It has clipboard read, editor, save/export, search, load/delete history (`QuickPasteViewModel.cs:164-170,192-357`). Storage is under `%LOCALAPPDATA%/MarkdownConverterPro/QuickPaste` (`QuickPasteStorageService.cs:17-22`).
- PDF Editor is a separate working window with page deletion, extraction, reversal, replacement, duplication and blank-page insertion commands (`PdfEditorViewModel.cs:76-83`). It links to the compressor and Image-to-PDF tool. The approved dashboard’s six-card composition omits it; preserve it via a small secondary route or contextual PDF Tools entry, subject to design approval.
- Image-to-PDF picker currently accepts PNG/JPG/JPEG/BMP/GIF/TIFF/TIF (`AvaloniaUiPlatformServices.cs:117-135`). WebP is not currently included. Five pre-existing local edits add rotate/reorder interactions; preserve them and review their behavior separately with the owner.
- PDF Compressor exposes save-as and replace-original commands (`PdfCompressorViewModel.cs:95-106`). Ghostscript is preferred; fallback renders pages to BMP and rebuilds a PDF (`PdfCompressorService.cs:46-90,189-267`), which can discard selectable text, vector detail and document semantics.
- Tray hide-on-close, explicit Exit, minimized startup and Linux runtime identity exist in `MainWindow.axaml.cs:217-255`, `App.axaml`, `Program.cs` and tray services. UI screenshots show the existing dark slate/teal product UI and separate tool windows.
- No image metadata viewer/editor/cleaner/batch implementation was found. There is no metadata engine or metadata-specific capability filtering.

## Baseline evidence

### Commands and outcomes

| Command | Exit | Result |
|---|---:|---|
| `git status --short --branch` | 0 | `main...origin/main`; five modified files listed below. |
| `git rev-parse HEAD` | 0 | `bb1bea02e5cce74903c720127fb4ecad68492ec0` |
| `dotnet restore MarkdownConverter.sln -p:NuGetAudit=true -p:NuGetAuditMode=all` | 0 | Restore succeeded; NuGet reported AngleSharp (moderate), Pkcs (moderate/high), and Tmds.DBus.Protocol (high). |
| `dotnet build MarkdownConverter.sln -c Release --no-restore` | 0 | Build succeeded, 0 errors, 10 warnings (the same package advisories repeated by project). |
| `dotnet run --project tests/MarkdownConverter.Tests/MarkdownConverter.Tests.csproj -c Release --no-build` | 0 | 10/10 harness checks passed. PDF test permits dependency failure; XLSX test checks file existence only. |
| `dotnet package list --project MarkdownConverter.sln --include-transitive --vulnerable --format json` | 0 | Reports vulnerabilities in Core, Desktop and tests. Root launcher audited separately with its `.csproj`. |
| `dotnet package list --project <each csproj> --outdated --include-transitive` | 0 each | Newer versions available for multiple direct/transitive dependencies; see dependency audit. |
| `dotnet package list --project MarkdownConverter.sln --deprecated --include-transitive` | 0 | `Avalonia.Diagnostics 11.2.1` reported Legacy/deprecated. |

The first attempted package-list invocations passed the solution as a bare positional argument; this SDK expects `--project <path>`. Those attempts exited 1 with CLI usage output and were corrected. No restore/build result relies on those failed listing invocations.

Screenshots supplied by the owner (current app, not V3) were inspected and hashed:

| Screen | Dimensions | SHA-256 | Source |
|---|---:|---|---|
| Main Markdown converter | 1227×934 | `765501D5678653118F624DB3035F7D0CAF46A35D3D862197F1D57DDB698EC7F9` | [visual-baseline/2026-12-03_13h07_45.png](visual-baseline/2026-12-03_13h07_45.png) |
| PDF Editor, empty state | 1302×939 | `E310B471C03E8C8B7DF001084B8EAC67A133E4F78756649726ADA431C4549543` | [visual-baseline/2026-12-03_13h07_51.png](visual-baseline/2026-12-03_13h07_51.png) |
| About | 602×689 | `C8473C149023FCEE953813DB58694330C3D3F6D0F9A88CC89F441EF2A43C7724` | [visual-baseline/2026-12-03_13h07_57.png](visual-baseline/2026-12-03_13h07_57.png) |

The approved reference was opened and visually inspected: [approved-dashboard-reference.png](../design/references/approved-dashboard-reference.png), 1536×1024, SHA-256 `1010E6343DC853762EF328A9405B22425A345004445B5502AA7F00AD53B6E2DA`. It remains the sole visual authority. Its copy and the owner-supplied screenshots in `docs/v3/visual-baseline/` match the original hashes. Screenshot files include the full captured app window; client-area dimensions, display scaling and DPI were not recorded. The desktop was also launched and its current converter screen observed live. The environment capture was not saved as a file and is not used as screenshot evidence. The live launch schedules the existing background update check; no installer was launched and network behavior was not instrumented.

### Pre-existing worktree edits (untouched)

- `src/MarkdownConverter.Core/Services/ImageToPdfService.cs`
- `src/MarkdownConverter.Core/ViewModels/ImageItemViewModel.cs`
- `src/MarkdownConverter.Core/ViewModels/ImageToPdfViewModel.cs`
- `src/MarkdownConverter.Desktop/UI/ImageToPdfWindow.axaml`
- `src/MarkdownConverter.Desktop/UI/ImageToPdfWindow.axaml.cs`

`git diff --stat` showed 299 insertions and 16 deletions. These edits add image rotation/reorder work and were present during build/test. Do not reset, overwrite or include them in a later change without owner direction.

## Risks ranked by severity and confidence

| Severity | Confidence | Finding / evidence |
|---|---|---|
| High | High | Forced NuGet audit finds `System.Security.Cryptography.Pkcs 8.0.1` with high and moderate advisories (GHSA-846f-f764-76mx; GHSA-2fmv-rv2c-59x7). Fixed 8.x version listed by the advisories is 8.0.2. Reachable code path requires investigation; package is in the product graph and signed PDF/document workflows deserve testing. |
| High | High | `Tmds.DBus.Protocol 0.20.0` has a high advisory (GHSA-xrw6-gwf8-vvr9), fixed on the 0.21 line at 0.21.3 or in 0.92.0. This is a Linux desktop dependency; peer spoofing/resource exhaustion and denial of service are described by the advisory. |
| High | Medium | Markdown HTML is rendered without an evident raw-HTML sanitization stage (`MarkdownPipelineFactory.cs`, `MarkdownToHtmlRenderer.cs`). PDF paths permit local file access (`PdfExporter.cs:124-136,212,271-275`) and remote resource loading is not explicitly blocked. Untrusted Markdown can therefore warrant local-file disclosure/SSRF review. Chromium adds `--no-sandbox` on Linux (`PdfExporter.cs:218-221`); do not pass untrusted HTML to that backend without a threat-model decision. |
| Moderate | High | `AngleSharp 1.4.0` is vulnerable to an HTML parser mismatch/mXSS issue; advisory fixed at 1.5.0. It is transitive through the conversion graph. Actual reachability in the product’s HTML-to-OpenXML path is uncertain and must be validated. |
| Moderate | High | Updater runs on window open and queries GitHub latest release (`AutoUpdaterService.cs:18,25-37`, invoked at `MainWindow.axaml.cs:252-255`). It selects the first asset by `.exe`/`.deb` extension, downloads to a predictable temp filename, checks no digest/signature, then prompts before launch (`AutoUpdaterService.cs:62-110`). No disable setting is evident. It is separate from the local-processing claim and should be disclosed/controlled. |
| Moderate | High | Tracked Windows dependency binaries have no Authenticode signature. The DLL reports `wkhtmltox 0.12.4.0`, while the tracked installer reports `0.12.6-1`; installer download script has no pinned SHA-256 verification (`packaging/windows/download-deps.ps1`). Recorded hashes are in the dependency audit. |
| Moderate | High | Compressor replaces existing destination by deleting it before moving the temp result (`PdfCompressorService.cs:99-108`). A failed move can lose the previous output. Render fallback rasterizes pages and loses selectable text/vector content. Cancellation/process cleanup and fidelity need targeted verification. |
| Moderate | High | Quick Paste writes index JSON non-atomically and uses independent service instances with no synchronization (`QuickPasteStorageService.cs:17-22,50-80,137-141`). Concurrent saves/deletes can race; a partial/corrupt index is swallowed and appears empty (`:38-47`). |
| Moderate | High | Existing console harness has ten hand-registered cases, no test framework, no PDF fixture/pixel output baselines and no broad tool regressions (`Program.cs:16-27`). PDF test treats missing rendering dependencies as a pass (`:181-219`); XLSX test verifies path existence, not workbook content (`:159-179`). |
| Moderate | High | `PACKAGING.md` claims Flatpak/Snap/tar.gz/AUR/Nix deliverables; release workflow only builds Windows EXE/MSIX/ZIP and Linux DEB/RPM/AppImage. macOS is in CI build/test matrix but has no release artifact job. README platform/security badges are not proof of tested native packages. |

## Packaging and platform evidence

- `.github/workflows/ci.yml` runs restore/build/harness on Windows, Ubuntu and macOS; no macOS distribution artifact is built.
- `.github/workflows/release.yml` builds Win-x64 EXE/MSIX/ZIP and Linux-x64 DEB/RPM/AppImage. It is tag-triggered. No ARM64 package job.
- `PACKAGING.md` describes additional formats not emitted by that workflow; reconcile claims before release.
- Tracked native binaries: `packaging/windows/deps/libwkhtmltox.dll` 29,765,120 bytes, SHA-256 `6763FCC0707ECA0A7F8D02495FB58D9C996282BD328573882D8BBBDE60666F19`; `wkhtmltox-installer.exe` 27,972,327 bytes, SHA-256 `1EFCFAF8472871268FD399865A3E62B435B91D4413009B80830EAAFF7A57D088`; `7zr.exe` 601,088 bytes, SHA-256 `4BEC0BC59836A890A11568B58BD12A3E7B23A683557340562DA211B6088058BA`. All were reported `NotSigned` by Windows Authenticode inspection.
- Current `src/MarkdownConverter.Desktop/runtimes/{win-x64,linux-x64}/native/` contains README placeholders only. Runtime native binaries must be confirmed per release artifact, not inferred from a developer machine.
- Existing on-disk `release/MarkdownConverter-Setup-x64.exe` is 75,614,077 bytes (timestamp 2026-07-23); it is not a fresh Phase 0 build or installer smoke test.

## Scope decisions and open questions

- Keep .NET 10, Avalonia, Core/Desktop separation, product identity, app/package IDs and existing data directories.
- Do not alter the approved dashboard’s six cards. Preserve PDF Editor through an owner-approved secondary route.
- Keep image metadata support claims off until engine, formats, provenance policy and fixture results are approved.
- Confirm whether the owner wants local processing described as “files processed locally” while retaining an explicit updater/network disclosure and disable control.
- Confirm treatment of signed C2PA credentials and attribution before any metadata cleaning policy is implemented.
- Baseline screenshot requested at 1536×1024/100% DPI was not captured to a repository file. Existing user screenshots document the current app at varying sizes; the approved reference hash/dimensions are recorded. Obtain a repeatable repository evidence capture location during the visual phase.
- Security advisories are from the NuGet source used by restore and linked GitHub Advisory Database pages. Native binary provenance/licensing still needs publisher/source-package validation; a hash by itself is not provenance.
