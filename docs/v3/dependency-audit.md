# MarkdownConverter V3 — dependency audit

Audit date: 2026-12-03. Source: forced NuGet audit/restore and `dotnet package list` against NuGet.org, local `project.assets.json` metadata, checked-in packaging files and Windows file/signature metadata. No package was changed or installed.

## Current direct dependencies

All project targets are `net10.0`. `Latest` is what installed SDK `10.0.401` reported from the configured NuGet sources on the audit date; it is not an instruction to upgrade blindly.

| Project | Package / declared version | Nuspec license | Reported latest | Decision |
|---|---|---|---|---|
| Desktop | Avalonia 11.2.1 | MIT | 12.2.1 | **Retain 11.2.1 for Phase 1**; keep Avalonia modules aligned. Treat v12 as a separately tested major migration, not a bulk update. |
| Desktop | Avalonia.Desktop 11.2.1 | MIT | 12.2.1 | Retain aligned with Avalonia 11 during initial V3 shell. |
| Desktop | Avalonia.Fonts.Inter 11.2.1 | MIT metadata | 12.2.1 | Retain; verify included font notices and fallback at each supported OS/DPI. |
| Desktop | Avalonia.Themes.Fluent 11.2.1 | MIT | 12.2.1 | Retain for existing controls while shell is rebuilt; keep major family aligned. |
| Desktop (Debug only) | Avalonia.Diagnostics 11.2.1 | MIT | 11.3.23 | **Replace/remove in a dedicated tooling change**: NuGet marks it Legacy and suggests `AvaloniaUI.DiagnosticsSupport`; verify package identity/API before editing. |
| Desktop / Core | Docnet.Core 2.6.0 | MIT | Not listed as outdated | Retain pending PDFium native inventory, license notice, OS/runtime and fixture validation. |
| Core / Desktop | PDFsharp 6.2.4 | MIT | 6.5.0 | Candidate minor update after PDF manipulation, image and compression fallback regression coverage. |
| Core | ClosedXML 0.105.0 | MIT | 0.105.1 | Candidate patch update after XLSX workbook-content regression. |
| Core | DinkToPdf 1.0.8 | No license expression/URL in cached nuspec | Not listed as outdated | **Do not assume a license or maintainability status**; verify upstream license and wrapper/native lifecycle. It fronts archived wkhtmltopdf. Replacement is a separately approved renderer decision. |
| Core | DocumentFormat.OpenXml 3.4.1 | MIT | 3.5.1 | Candidate minor update with DOCX/XLSX regression coverage. |
| Core | HtmlToOpenXml.dll 3.3.1 | MIT | 3.5.0 | Candidate update with untrusted HTML/DOCX security and output comparison. |
| Core | Markdig 1.3.2 | BSD-2-Clause | 1.6.0 | Candidate update after Markdown compatibility/security tests; current pipeline permits advanced extensions. |
| Core | System.Formats.Asn1 10.0.2 | MIT | 11.0.0 | Retain net10-compatible version for now; verify direct reference necessity and API/runtime compatibility before adjustment. |
| Core | System.IO.Packaging 10.0.2 | MIT | 11.0.0 | Retain net10-compatible version for now; verify whether explicit package is required versus shared framework dependency. |
| Core | System.Text.Json 10.0.2 | MIT | 11.0.0 | Retain net10-compatible version for now; verify direct reference necessity and runtime selection. |

`NuGetAudit` is set to `false` in root, Core, Desktop and test project files; product projects also suppress `NU1510`. The Phase 0 forced restore (`-p:NuGetAudit=true -p:NuGetAuditMode=all`) succeeded and demonstrated advisories are available from configured sources. The reason for disabling audit is not documented in these projects. Restore audit should be re-enabled as a narrowly scoped follow-up; do not retain a blanket suppression. `NU1510` suppression needs a separate justification/removal review.

## Vulnerable transitive dependencies

| Package / resolved | Affected projects | Advisory and scope | Patched version / decision |
|---|---|---|---|
| `AngleSharp 1.4.0` | Root launcher, Core, Desktop, tests | Moderate GHSA-pgww-w46g-26qg / CVE-2026-54570. HTML parsing mismatch can bypass sanitizers in affected parse/serialize/reparse flows. Reachability in HtmlToOpenXml is not established by this static audit. | Patched at 1.5.0; SDK reports 1.11.0 latest. Move the graph to a fixed release, preferably through its parent dependency; add adversarial HTML/DOCX regression. |
| `System.Security.Cryptography.Pkcs 8.0.1` | Root launcher, Core, Desktop, tests | High GHSA-846f-f764-76mx / CVE-2026-84008 and Moderate GHSA-2fmv-rv2c-59x7 / CVE-2026-70162. Signed CMS/X.509 parser denial of service; one issue is Windows-specific. Both advisories mark 8.0.1 affected. | Patched 8.0.2 on the 8.x branch (also 10.0.13/9.0.21 on newer branches). Prefer 8.0.2 pending parent graph/API checks, then test signed PDF/OpenXML inputs. Do not assume only self-contained packages are affected. |
| `Tmds.DBus.Protocol 0.20.0` | Root launcher, Desktop | High GHSA-xrw6-gwf8-vvr9 / CVE-2026-39959. Local D-Bus peer can spoof signals and exhaust resources/crash clients; Linux-relevant. | Patched at 0.21.3 on the 0.21 branch or 0.92.0. Pin the smallest compatible fixed release and verify Avalonia Linux integration. |

## Transitive package inventory and disposition

The following resolved packages were present in Core/Desktop/test `project.assets.json`; declared licenses come from cached nuspec metadata and must be confirmed in third-party notices for distributed binaries. “Retain” means no Phase 0 evidence justifies replacing it; it is not a vulnerability clearance.

| Package / resolved version | License metadata | Reported state / disposition |
|---|---|---|
| Avalonia.Angle.Windows.Natives 2.1.22045.20230930 | License file | Retain with Avalonia 11; validate native provenance and include license. |
| Avalonia.Controls.ColorPicker 11.2.1 | MIT | Retain aligned with Avalonia 11. |
| Avalonia.Controls.DataGrid 11.2.1 | MIT | Retain aligned with Avalonia 11. |
| Avalonia.FreeDesktop 11.2.1 | MIT | Retain aligned with Avalonia 11; test Linux tray/desktop session. |
| Avalonia.Native 11.2.1 | MIT | Retain aligned with Avalonia 11; cross-platform smoke tests required. |
| Avalonia.Remote.Protocol 11.2.1 | MIT | Retain aligned; confirm debug-only reachability and packaged presence. |
| Avalonia.Skia 11.2.1 | MIT | Retain; rendering/DPI comparison needed. |
| Avalonia.Themes.Simple 11.2.1 | MIT | Retain while investigating why the transitive package is present alongside Fluent. |
| Avalonia.Win32 11.2.1 / Avalonia.X11 11.2.1 | MIT | Retain aligned with Avalonia 11; validate on real Windows/Linux. |
| Avalonia.BuildServices 0.0.29 | No license metadata in cached nuspec | Retain only if required by build graph; identify purpose, provenance and notice before release. |
| ClosedXML.Parser 2.0.0 / ExcelNumberFormat 1.1.0 | MIT | Retain with ClosedXML; update with its tested patch upgrade. |
| DocumentFormat.OpenXml.Framework 3.4.1 | MIT | Keep version aligned with DocumentFormat.OpenXml; update with tested 3.5.1 candidate. |
| RBush.Signed 4.0.0 | MIT | Retain as PDFsharp dependency; include notice. |
| MicroCom.Runtime 0.11.0 | MIT | Retain aligned to Avalonia; no independent update without package graph evidence. |
| Microsoft.Extensions.DependencyInjection.Abstractions 8.0.2 / Microsoft.Extensions.Logging.Abstractions 8.0.3 | MIT | Retain until parent package compatibility is mapped; SDK reports newer majors, which are not automatic compatible replacements. |
| Microsoft.NETCore.Platforms 1.0.1 / NETStandard.Library 1.6.0 | Microsoft reference license URL | Legacy compatibility metapackages; retain unless parent package update removes them cleanly. No direct update is recommended. |
| HarfBuzzSharp 7.3.0.2 and native assets Linux/macOS/Win32 7.3.0.2, WebAssembly 7.3.0.3-preview.2.2 | Microsoft license URL; WebAssembly metadata MIT | Retain with Avalonia/Skia; verify only relevant RIDs ship and notices are complete. |
| SkiaSharp 2.88.8 and native assets Linux/macOS/Win32/WebAssembly 2.88.8 | Microsoft license URL | Retain pending compatible Avalonia/Skia updates, native provenance, RID trimming and notices. |
| SixLabors.Fonts 1.0.0 | Apache-2.0 | Retain for PDFsharp until tested update; include Apache notice. |
| `System.Security.Cryptography.Pkcs 8.0.1` | MIT | See vulnerability table; update. |
| `AngleSharp 1.4.0` | MIT | See vulnerability table; update. |
| `Tmds.DBus.Protocol 0.20.0` | MIT | See vulnerability table; update. |

The direct/transitive split varies by project: shared dependencies can be direct in Core but transitive in Desktop/tests. The root launcher resolves the Desktop+Core graph; its audit was run separately because it is absent from `MarkdownConverter.sln`.

## Native/external dependencies and packaging

| Item | Observed version / platform | License / provenance | Decision |
|---|---|---|---|
| `libwkhtmltox.dll` | File version 0.12.4.0; Windows x64; tracked in `packaging/windows/deps/`; SHA-256 `6763FCC0707ECA0A7F8D02495FB58D9C996282BD328573882D8BBBDE60666F19` | Authenticode status `NotSigned`; license/provenance notice not established by repository metadata. | Reconcile with installer version; verify upstream hash/signature, source, license and native ABI. No release until mismatched native dependencies are explained. |
| `wkhtmltox-installer.exe` | File version 0.12.6-1; tracked; SHA-256 `1EFCFAF8472871268FD399865A3E62B435B91D4413009B80830EAAFF7A57D088` | Authenticode `NotSigned`. `download-deps.ps1` downloads from GitHub release URL but has no expected digest. Upstream wkhtmltopdf is archived and documents untrusted-HTML risk. | Pin and verify source artifact; review installer side effects and wkhtmltopdf license obligations. Avoid executing during Phase 0. |
| `7zr.exe` | File/product version 26.00; tracked; SHA-256 `4BEC0BC59836A890A11568B58BD12A3E7B23A683557340562DA211B6088058BA` | Authenticode `NotSigned`; package/source/license provenance not recorded in repo. | Verify source and applicable 7-Zip license/redistribution notices or replace with a verified tool. |
| PDFium | `Docnet.Core 2.6.0` native dependency; checked-in runtime folder contains README placeholders. A `build-msix\AppX\pdfium.dll` exists on disk, but its version/provenance/build relation was not proven here. | Verify Docnet/PDFium distribution notices and binary source per RID. | Report exact runtime files for each final artifact; do not infer from stale build output. |
| Ghostscript | Optional runtime; no `gs`, `gswin64c`, or `gswin32c` found on PATH; not in the tracked Windows dependency folder above. | Ghostscript distribution can have AGPL/commercial obligations; no bundled artifact/license was found in this checkout. | Do not bundle solely because a developer machine has it. Confirm runtime availability and package obligations. |
| ExifTool | Not installed/found; no package reference or bundled binary. | No license/package selection made. | Phase 3 must compare pinned ExifTool with a managed read/write alternative and decide exact per-package delivery model before implementation. |

`README.md` says PDF export needs a native `libwkhtmltox` runtime under each RID, while the release workflow also publishes the root launcher. Windows installer script invokes the wkhtmltox installer and modifies machine-level PATH/registry state. Verify exact behavior in a clean VM before release. `src/MarkdownConverter.Desktop/runtimes` currently has only README files for Windows/Linux x64.

## Advisory and update sequence proposal

1. Restore continuous NuGet audit and address Pkcs 8.0.1, Tmds.DBus.Protocol 0.20.0 and AngleSharp 1.4.0 first, in isolated changes with relevant regression tests.
2. Keep Avalonia 11 aligned during dashboard construction; plan major v12 only after API, visual, accessibility, native and all-platform test coverage.
3. Update data/export libraries one at a time (ClosedXML, OpenXML/HtmlToOpenXml, Markdig, PDFsharp), with actual output compatibility and security cases.
4. Verify every native dependency’s source hash, version, platform, license/notice and package inclusion. Separate any wkhtmltopdf renderer replacement into an approved ADR.
5. Evaluate direct System.* package references and package pruning only after restoring audit and checking runtime/API behavior. Do not suppress warnings wholesale or run a bulk update.

## Sources

- `dotnet restore MarkdownConverter.sln -p:NuGetAudit=true -p:NuGetAuditMode=all`
- `dotnet package list --project MarkdownConverter.sln --include-transitive --vulnerable --format json`
- `dotnet package list --project <each project> --outdated --include-transitive` and `--deprecated --include-transitive`
- [GHSA-pgww-w46g-26qg](https://github.com/advisories/GHSA-pgww-w46g-26qg), [GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx), [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7), [GHSA-xrw6-gwf8-vvr9](https://github.com/advisories/GHSA-xrw6-gwf8-vvr9)
- [NuGet audit docs](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages), [`dotnet package list`](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-package-list), [wkhtmltopdf status](https://wkhtmltopdf.org/status)
- ExifTool docs to revisit in Phase 3: [format support](https://exiftool.org/), [install](https://exiftool.org/install.html), [FAQ](https://exiftool.org/faq.html), [CLI reference](https://exiftool.org/exiftool_pod.html).
