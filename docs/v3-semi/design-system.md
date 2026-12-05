# Semi/Ursa design source

The approved, source-based prototype is `ui-spike/` recovered from `stash@{0}` into this worktree. Its project is standalone and does not reference or rewrite Core/Desktop.

Evidence: `ui-spike/MarkdownConverter.UiSpike.csproj`, `App.axaml`, `MainWindow.axaml`, `MainWindow.axaml.cs`, `ToolCard.*`, and `Assets/*.svg`. The app requests Dark variant, loads Semi's `SemiTheme` and Ursa's Semi theme, and defines charcoal neutral surfaces, purple accent, colored outline SVGs, grouped persistent sidebar, neutral borders, green privacy indicator, and professional spacing. Its single UrsaWindow is fixed-size in source; confirm exact dimensions and chrome against owner requirements before implementation.

Recovered package pins and compatibility evidence live in `dependency-audit.md`. The source builds successfully as `MarkdownConverter.UiSpike.dll` on .NET 10 / Windows x64. Build success establishes XAML/package compile compatibility only; a live native visual capture remains outstanding. Historical compiled files under the original checkout's ignored `ui-spike/bin` are not source of truth.

Later production work should centralize tokens and use actual Semi/Ursa controls. Proposed spacing scale: 4, 8, 12, 16, 20, 24 DIP. Centralize palette, typography, radii, control dimensions, spacing, and interaction states. Validate the source's actual control use and theme APIs before creating wrappers. Keep production Core free of Avalonia. Do not copy old branch glossy PNG resources or recreate the spike from screenshots.

## Phase 2 production components

- `Button.toolCard` and `ToolCard` adapt the approved spike card pattern for Overview. Cards share a 12 DIP radius, neutral border, 14 DIP padding, icon surface and colored SVG, title, description, and focus/hover/pressed states. Available cards navigate through `MainWindow.NavigateTo`; unavailable metadata cards remain readable, disabled, and labeled Coming Soon.
- Standard controls retain a 36 DIP minimum height. Sidebar navigation uses 34 DIP rows so routes fit beside the persistent version/privacy area without a sidebar scrollbar.
- Disabled command buttons retain readable text on raised surfaces; disabled primary actions use muted text and neutral borders. Green is reserved for success, privacy, and positive status.
- Overview uses three equal columns and two equal rows. Its concise local-processing note appears in the dashboard footer; the sidebar note is hidden on Overview to avoid repetition.
