# Resource inventory

## Centralized UI resources

Production shared values and styles live in `src/MarkdownConverter.Desktop/App.axaml`: charcoal backgrounds and neutral panels, purple accent and hover colors, green success/local-processing colors, red error colors, primary/secondary/muted text, 4/8/12/16/20/24 DIP spacing tokens, 6/8/12 corner radii, 36 DIP standard control height and 34 DIP sidebar navigation height, shared buttons, tool cards, panels, inputs, progress bars, and list defaults.

Hosted view XAML no longer defines duplicate application-wide control styles. Quick Paste retains page-specific ListBoxItem padding and spacing. About retains the hyperlink hover treatment. `StatusKindToBrushConverter` uses purple for information and semantic green/red for success/error; toast fills preserve green/red success/error meaning.

## Runtime assets

| Asset | Use / reference |
|---|---|
| `Assets/md_converter.ico` | Executable icon, native window icon, tray icon, About window icon |
| `Assets/md_converter.png` | Compact branding in About and existing hosted tool headers |
| `Assets/Icons/overview.svg` | Sidebar Overview |
| `Assets/Icons/markdown.svg` | Sidebar and Overview Markdown Converter |
| `Assets/Icons/quickpaste.svg` | Sidebar and Overview Quick Paste |
| `Assets/Icons/image.svg` | Sidebar and Overview Image to PDF; image-to-PDF empty state |
| `Assets/Icons/compress.svg` | Sidebar and Overview PDF Compressor |
| `Assets/Icons/pdf-editor.svg` | Sidebar PDF Editor |
| `Assets/Icons/search.svg` | Disabled Metadata Viewer sidebar and Coming Soon card |
| `Assets/Icons/shield-check.svg` | Disabled Metadata Cleaner sidebar and Coming Soon card |
| `Assets/Icons/history.svg` | Sidebar History |
| `Assets/Icons/settings.svg` | Sidebar Settings |
| `Assets/Icons/offline.svg` | Persistent local-processing indicator |

`UI/ToolCard.axaml` and `ToolCard.axaml.cs` provide the reusable dashboard card; `UI/OverviewDashboardView.axaml` declares the six cards and their centralized route callbacks. `Services/MainWindowOwnerProvider.cs` supplies the XAML-loader fallback owner; production routes inject the primary window directly.

All listed production resources are referenced from current XAML or project configuration. The unused production copy of `Assets/Icons/folder-open.svg` was removed after searching source, XAML, and packaging references; its separate `ui-spike/Assets/folder-open.svg` remains in use by the reference prototype. No branding, tray, installer, or historical documentation asset was removed.

## Superseded resources and packaging

The old standalone `ImageToPdfWindow`, `PdfCompressorWindow`, `PdfEditorWindow`, and `QuickPasteWindow` XAML/code-behind files were replaced by hosted `UserControl` views. The approved spike remains separate. Legacy Blue V3 resources were not imported. `build-msix/AppX/*.deps.json` are old generated outputs and can contain Fluent references; they were not edited. Production project dependency output was checked separately and contains no Fluent package.
