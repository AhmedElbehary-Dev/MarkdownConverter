# Visual acceptance

## Observed at 100% Windows scaling

- Actual root production launch displayed Semi/Ursa native caption controls and a fixed 1060×660 DIP workspace. Caption controls remained in a clear top band, above the page header.
- The sidebar showed all four groups, colored SVG outline icons, purple Overview selection, disabled Metadata Viewer/Cleaner rows, local-processing indicator, and version `2.1.1` without clipped labels.
- The shared page header showed Back, Workspace breadcrumb, current route title, and About. The Markdown Converter hosted view fit inside the workspace content panel and retained its existing file-drop, format, progress, and conversion controls.
- The Overview is deliberately a Phase 2 notice, not a dashboard. Metadata actions are disabled and identify their unavailable state.
- Keyboard Tab moved focus from the selected Markdown Converter item to Image to PDF; focus was visibly reported by UI Automation.
- Navigation from Markdown Converter to Quick Paste and Back restored Markdown Converter and its matching header/breadcrumb. Views are cached to preserve tool state.

## Captures

- [Production shell](visual-qa/phase-1/production-shell.jpg): initial Overview, native chrome, sidebar, disabled metadata state, processing indicator, version.
- [Hosted Markdown Converter](visual-qa/phase-1/hosted-markdown-converter.jpg): active navigation, breadcrumb, hosted controls, and shell frame.

Both files are actual Windows.Graphics.Capture screenshots from the Release root launcher. Quick Paste was inspected during navigation, but no capture was retained because the existing clipboard auto-fill displayed unrelated user clipboard contents.

## Limits

Only 100% display scaling was available in the current session. 125% and 150%, other platforms, application tray restore/exit behavior, packaging, and other complete tool workflows were not visually tested. The native screenshot and accessibility observations are evidence for this Windows run, not a cross-platform acceptance claim.
