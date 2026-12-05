# Rebranding Verification Plan

## Build and regression

- `dotnet build MarkdownConverter.sln -c Release`
- `dotnet build MarkdownConverter.csproj -c Release`
- `dotnet run --project tests/MarkdownConverter.Tests/MarkdownConverter.Tests.csproj -c Release --no-build`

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

This audit did not complete native tray UI verification because Computer Use was stopped by Escape. Code inspection and unit harness are not evidence of native tray behavior. Record platform, build, steps, observed result and screenshots before claiming compatibility.
