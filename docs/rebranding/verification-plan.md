# Rebranding Verification Plan

## Build and regression

- `dotnet build MarkdownConverter.sln -c Release`
- `dotnet build MarkdownConverter.csproj -c Release`
- `dotnet run --project tests/MarkdownConverter.Tests/MarkdownConverter.Tests.csproj -c Release --no-build`

## Approved assets and reproducibility

- Verify the archive SHA-256 and ZIP integrity before extraction.
- Verify all source files are RGBA PNGs at the approved dimensions and byte-identical to the archive entries.
- Compare lockup artwork at master bounds `(64,84,1127,1106)` and lockup bounds `(64,64,1127,1086)` as raw RGBA bytes; verify artwork hash `254eef5e2bf35e8b9270c800a0ad7a8ab305711a7c74a48fe79ddeb6922abe7b`.
- Run `python scripts/generate-brand-assets.py --source-dir src/MarkdownConverter.Desktop/Assets/Branding/source --output-dir src/MarkdownConverter.Desktop/Assets/Branding/generated --manifest docs/rebranding/asset-manifest.json --preview docs/rebranding/visual-qa/phase-2.2/contact-sheet.png` with Python 3.14.4 and Pillow 12.2.0.
- Repeat the command and compare every generated SHA-256; inspect PNG dimensions, ICO frames, alpha and manifest values.
- Review Avalonia resources: source masters and unreferenced generated assets must stay out of the executable; retain only resources currently referenced by the application.
- Review Windows executable/taskbar/tray, Inno Setup, WiX, MSIX, Linux DEB, RPM, AppImage, Flatpak/Snap packaging and desktop-entry requirements without changing identities or release contracts.
- Run `dotnet restore MarkdownConverter.sln -p:NuGetAudit=true` and report advisories separately from build warnings.

## Compatibility

- Fresh install and in-place upgrade from the latest MarkdownConverter Pro release for each supported installer.
- Confirm Quick Paste history/index and preferences are retained at existing paths/schema; confirm Windows startup Run entry remains effective.
- Confirm package identity, publisher, upgrade codes, Linux app IDs, WM class, install paths, shortcuts, and uninstall cleanup.
- Validate update discovery against release metadata containing every published platform asset; check the updater selects the right asset and existing feed remains reachable.
- Verify root launcher and existing conversion, Quick Paste, PDF and image workflows.

## Native rendering/lifecycle

- Test window/sidebar, Overview, About, accessibility names, taskbar and tray icons at normal and high DPI.
- Verify tray restore, Quick Paste menu action, close-to-tray, explicit Exit while idle, and explicit Exit while operations run from a hidden window. Confirm the warning is visible, work continues, second Exit succeeds after completion, and no operation is abandoned.
- Repeat supported Linux desktop integration and package upgrade/removal checks.

This audit did not complete native tray UI verification because Computer Use was stopped by Escape. Code inspection and unit harness are not evidence of native tray behavior. Phase 2.2 contact-sheet review is static image evidence, not native OS rendering evidence. Record platform, build, steps, observed result and screenshots before claiming compatibility.
