# Semi/Ursa design source

The approved, source-based prototype is `ui-spike/` recovered from `stash@{0}` into this worktree. Its project is standalone and does not reference or rewrite Core/Desktop.

Evidence: `ui-spike/MarkdownConverter.UiSpike.csproj`, `App.axaml`, `MainWindow.axaml`, `MainWindow.axaml.cs`, `ToolCard.*`, and `Assets/*.svg`. The app requests Dark variant, loads Semi's `SemiTheme` and Ursa's Semi theme, and defines charcoal neutral surfaces, purple accent, colored outline SVGs, grouped persistent sidebar, neutral borders, green privacy indicator, and professional spacing. Its single UrsaWindow is fixed-size in source; confirm exact dimensions and chrome against owner requirements before implementation.

Recovered package pins and compatibility evidence live in `dependency-audit.md`. The source builds successfully as `MarkdownConverter.UiSpike.dll` on .NET 10 / Windows x64. Build success establishes XAML/package compile compatibility only; a live native visual capture remains outstanding. Historical compiled files under the original checkout's ignored `ui-spike/bin` are not source of truth.

Later production work should centralize tokens and use actual Semi/Ursa controls. Proposed spacing scale: 4, 8, 12, 16, 20, 24 DIP. Centralize palette, typography, radii, control dimensions, spacing, and interaction states. Validate the source's actual control use and theme APIs before creating wrappers. Keep production Core free of Avalonia. Do not copy old branch glossy PNG resources or recreate the spike from screenshots.
