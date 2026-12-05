# Identity Compatibility Matrix

| Identity | Existing source | Classification | Proposed treatment | Compatibility risk / verification |
|---|---|---|---|---|
| Product display name and slogan | XAML, tray, About, overview, docs | CHANGE | Nuvokitra; “Everyday tools. One private workspace.” | Low for display; check accessibility and native window/taskbar rendering. |
| Tool names | Overview and routes | PRESERVE | Keep Markdown Converter, Quick Paste, Image to PDF, PDF Compressor, PDF Editor | Avoid implying unavailable Metadata Viewer/Cleaner work. Verify card/route parity. |
| Project, assembly, namespace, root exe | Solution/projects and launcher | PRESERVE | No renames | Root launch and assembly/resource binding; build solution and launcher. |
| App data and Quick Paste schema | `%LOCALAPPDATA%/MarkdownConverterPro/QuickPaste` | PRESERVE | Keep path and JSON schema | Data loss risk; upgrade test with seeded history/preferences. |
| Windows startup registration | Run key value `MarkdownConverterPro` | PRESERVE | Keep name and command | Existing startup toggles must continue to read/remove same entry. |
| Linux desktop integration | X11 WM class `markdown-converter-pro` | PRESERVE | Keep app ID/class | Pinned launchers/taskbar association; test supported display protocols. |
| MSIX identity and publisher | Windows AppxManifest | PRESERVE | No identity or publisher change | Store/update continuity. |
| Installer IDs, registry keys, install paths | Inno and WiX scripts | PRESERVE | No GUID/key/path change | Upgrade, uninstall and data retention tests. Display name can be separately changed. |
| Linux app IDs/package names/paths | Flatpak, DEB, RPM, Snap and AppImage scripts/manifests | PRESERVE / MIGRATE | Retain existing upgrade IDs/paths; display metadata only after package-specific tests | The current definitions are inconsistent; do not invent a unified contract. |
| Update feed/repository/artifact names | GitHub endpoint, release workflow, updater filename suffix selection | PRESERVE | Keep current release URLs and suffixes | Updater currently chooses the first `.exe` or `.deb`; test fixture selection before any change. |
| Logo/app icons | Approved masters under `Assets/Branding/source/` | DERIVE | Generated lockup and mark used by UI; generated ICO used by executables, window, and tray; generated platform PNGs used by MSIX/Linux packaging | Static dimensions and resource references checked; native taskbar/tray rendering remains unverified. |
| Colored SVG tool icons | Desktop `Assets/Icons/*.svg` | PRESERVE | Keep unchanged | They describe tools, not product identity. |
| History, authorship, copyright and license | Changelog/license/attribution | PRESERVE / DEFER | No historical/legal edits | Separate legal review if needed. |
