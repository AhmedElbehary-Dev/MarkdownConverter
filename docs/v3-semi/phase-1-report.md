# Phase 1 report

Date: 2026-12-04. Branch: `feature/v3-semi-workspace`. Baseline: `e2dec30409fdc6e0918887000f7e30be32be2f23`. Scope: Semi.Avalonia + Ursa design foundation and production workspace shell. Phase 2 has not started.

## Implementation

- Replaced the production Fluent application theme with Semi.Avalonia 11.2.1 and Ursa 1.3.0 / Ursa Themes Semi 1.3.0. Avalonia remains 11.2.1; SVG rendering remains 11.2.0.2. Stable Ursa was chosen over the recovered beta after a successful restore, build, and native launch.
- Centralized charcoal surfaces, purple accent, green success/privacy, error colors, typography, spacing tokens, radii, shared buttons, panels, inputs, progress, and list defaults in `src/MarkdownConverter.Desktop/App.axaml`. Removed duplicate style blocks from hosted views; Quick Paste list spacing and About link treatment remain scoped.
- Replaced the production multi-window flow with one fixed 1060×660 `UrsaWindow`, native caption controls, a caption-safe top margin, grouped sidebar, shared header, breadcrumb and back controls, content host, local-processing indicator, and assembly-derived version label.
- Hosted Markdown Converter, Quick Paste, Image to PDF, PDF Compressor, and PDF Editor as cached views. History shares Quick Paste storage and view. Metadata Viewer and Cleaner stay disabled. Overview remains a Phase 2 notice.
- Added route history with duplicate-route suppression and forward-history truncation. Back, breadcrumb, title, and active navigation synchronize. Existing tray commands route Quick Paste into the primary window.
- Added explicit thumbnail cleanup for removed Image-to-PDF and PDF Editor collection items, plus shutdown disposal for cached disposable views.
- Corrected the root launcher dependency manifest: its first runtime attempt failed to load `Semi.Avalonia` even though the Desktop project built. The root now directly references the same four UI packages so root output resolves the UI assemblies.
- Removed the unused production copy of `Assets/Icons/folder-open.svg` after a repository-wide reference search confirmed it is used only by the separate spike. No application identity or branding asset was removed.

## Dependency and resource decisions

The root production dependency list contains Semi, Ursa, SVG, and Avalonia's Simple theme, with no Fluent package. Package metadata declares MIT for each direct UI package. The full transitive license inventory remains a shipping review item. The recovered `ui-spike/` remains separate and unchanged. Old `build-msix/AppX/*.deps.json` files may still record Fluent because they are generated artifacts; the source packaging scripts and installer outputs were not changed or smoke-tested.

## Verification

- `dotnet restore MarkdownConverter.sln -p:NuGetAudit=true -p:NuGetAuditMode=all`: passed.
- `dotnet build MarkdownConverter.sln -c Release --no-restore`: passed, 0 errors, 11 warnings.
- `dotnet build MarkdownConverter.csproj -c Release --no-restore`: passed, 0 errors, 7 warnings.
- `dotnet run --project tests/MarkdownConverter.Tests/MarkdownConverter.Tests.csproj -c Release`: passed, all 12 harness checks. Navigation checks: `WorkspaceNavigationState_PreservesHistoryAndIgnoresRepeatedRoute` and `WorkspaceNavigationState_TruncatesForwardHistoryAfterBranch`.
- `dotnet list MarkdownConverter.csproj package --include-transitive`: confirmed the root production graph has no Fluent package and resolves Semi.Avalonia 11.2.1, Irihi.Ursa 1.3.0, Irihi.Ursa.Themes.Semi 1.3.0, and Avalonia.Svg.Skia 11.2.0.2.
- Launched the Release root executable at `bin/Release/net10.0/MarkdownConverter.exe`. Native Windows inspection confirmed Semi/Ursa chrome, fixed-size shell, grouped navigation, Overview notice, hosted Markdown Converter, active navigation/header/breadcrumb, disabled metadata actions, and Tab focus movement. Markdown Converter → Quick Paste → Back returned to Markdown Converter.
- Native screenshots at 100% scaling are in `docs/v3-semi/visual-qa/phase-1/`. The display offered no 125% or 150% setting for this run.

## Remaining findings

1. The audited graph still reports AngleSharp 1.4.0 (moderate), System.Security.Cryptography.Pkcs 8.0.1 (high and moderate), and Tmds.DBus.Protocol 0.20.0 (high). These remain existing transitive advisories and were not upgraded in this phase.
2. Tray restoration, explicit exit, installer/package launch, other operating systems, and 125%/150% scaling were not runtime-tested. Existing tray commands and hide-on-close paths remain in code.
3. Hosted screens preserve existing tool UI. Full workflow regression beyond the existing 12-check harness was not performed.
4. Screenshot review was limited to Windows at 100% scale. Review [visual-acceptance.md](visual-acceptance.md) for observed layout and limits.

## Stop gate

Phase 1 implementation and requested checks are complete. Do not begin the Overview dashboard or tool redesigns until independent review and owner approval. No commit, push, merge, tag, or release was made.
