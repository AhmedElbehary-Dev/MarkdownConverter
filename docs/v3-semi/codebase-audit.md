# Codebase audit

Audit scope: clean baseline `22589b759815bb7413443652d1d8153f48fa82df`, plus read-only comparison with the recovered V3 branch and recovery of the approved UI spike source. No product implementation changes.

## Structure and disposition

| Area | Findings | Disposition |
|---|---|---|
| Root launcher and solution | Root `MarkdownConverter.csproj` is the release WinExe launcher and copies native runtime payloads. Solution contains Core, Desktop, and a console regression harness; launcher is outside the solution. | KEEP; include root launcher in packaging/build checks. |
| Core/Desktop boundary | Core contains view models, conversion/export and PDF services, models, and UI/platform abstractions. Desktop contains Avalonia windows, dialogs, native picker/clipboard/shell implementations, tray integration, and lifecycle. Core currently has no Avalonia reference. | KEEP; preserve separation and interfaces. |
| Markdown pipeline | Markdig-based conversion service exports PDF, DOCX, XLSX; root view model handles multi-file validation/conversion, paths, overwrite, progress, and notifications. | KEEP; do not rewrite working engines. |
| Quick Paste | Separate window and tray entry; clipboard/editor/history/search/export with local storage under `%LOCALAPPDATA%/MarkdownConverterPro/QuickPaste`. | REUSE service and storage; host its view later without changing schema/path. |
| PDF Editor | Separate window and Core service/view model; page deletion, extraction, reverse, replacement, duplication, blank insertion; thumbnails require explicit disposal review. | REUSE operations; navigation route and resource lifetime require REFACTOR. |
| Image-to-PDF | Separate window/service/view model; picker supports PNG/JPG/JPEG/BMP/GIF/TIFF/TIF. No WebP picker support. | REUSE; review rotation/reordering from old branch independently. |
| PDF Compressor | Separate window/service/view model; Ghostscript preferred with raster fallback that can lose text/vector semantics. | REUSE; communicate fallback limitation and test process/resource cleanup. |
| App shell/theme | One primary startup window plus tool windows/dialogs. Production app loads FluentTheme, uses slate/teal resources and is resizable 980×700. | REPLACE shell/theme only in approved later phases; retain required app lifecycle/native chrome. |
| Assets | Baseline includes app PNG/ICO assets; old V3 branch adds SVGs and generated glossy PNG backgrounds/cards. Spike contains colored SVGs. | REUSE native spike SVGs; DEFER image/resource removal until packaging and runtime references are audited. |
| Metadata tools | No metadata viewer/editor/cleaner service or engine found. | DEFER until engine, formats, preservation policy, and packaging are approved. |
| Tests/CI | Console harness has 10 checks; CI matrix targets Ubuntu, Windows, macOS. CI trigger currently targets `main`; release workflow publishes root launcher and packages. | KEEP harness/CI; REFACTOR coverage and branch triggers only in a separately reviewed phase. |
| Packaging/updater | Windows Inno/MSIX and Linux packaging scripts/manifests exist; release scripts include third-party PDF binaries. Auto-updater exists in Desktop. Docs and scripts are inconsistent in claimed packages/dependencies. | KEEP identities and upgrade paths; REFACTOR documentation and audit actual clean-install behavior before release. |
| Dependencies | Direct versions and advisories are recorded in `dependency-audit.md`; blanket NuGet audit disable is present. | KEEP current pins for Phase 0; REFACTOR audit policy and remediate advisories before release. |

## Key inconsistencies and cleanup candidates

- Multiple application shell implementations exist across production `MainWindow`, old V3 workspace, and the standalone spike. The spike is not the production startup project.
- Old V3 branch combines useful navigation/functionality changes with obsolete visuals (blue wave/glow and raster card icons) and has no Semi/Ursa integration. Do not cherry-pick the shell wholesale.
- `.vscode` launch/build targets the root app, explaining why opening the repository starts the legacy shell.
- Package projects set `NuGetAudit=false`; explicit audited restore still finds known vulnerable transitives.
- Packaging README describes artifacts and dependencies that do not fully match the workflows/scripts. Verify generated artifacts and native payload inclusion in a clean environment before release.
- Keep unused-resource claims provisional: XAML, compiled resources, tray icons, installer manifests, and runtime copy rules all need cross-reference before any removal.

## Limits

This is a source and configuration audit, not a full manual walkthrough of every feature or a cross-platform package smoke test. Audit classifications and recovery candidates are detailed in the companion parity, cleanup, and recovery reports.
