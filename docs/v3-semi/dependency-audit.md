# Dependency audit

Baseline restore used .NET SDK 10.0.401 on Windows x64, with `NuGetAudit=true` and `NuGetAuditMode=all`. Baseline target is `net10.0`. Phase 1 keeps Avalonia at 11.2.1 and replaces the production Fluent theme with Semi.Avalonia and Ursa. The separate `ui-spike/` remains an unchanged reference.

## Approved Semi/Ursa spike pins

| Package | Version | Audit result |
|---|---:|---|
| Avalonia | 11.2.1 | Matches baseline Avalonia version. |
| Avalonia.Desktop | 11.2.1 | Matches baseline. |
| Avalonia.Themes.Fluent | 11.2.1 | Historical spike reference only; no longer a production direct or transitive dependency after Phase 1. |
| Semi.Avalonia | 11.2.1 | Exact Semi theme package; compatible with Avalonia 11.2.1 by version alignment; spike builds. |
| Avalonia.Svg.Skia | 11.2.0.2 | SVG rendering package; spike builds. |
| Irihi.Ursa | 1.3.1-beta11.2.0.1 | Beta package; builds with Avalonia 11.2.1. Keep exact pin for prototype recovery; review prerelease risk before production adoption. |
| Irihi.Ursa.Themes.Semi | 1.3.0 | Semi theme integration; builds with the recovered Ursa pin. |

The spike's `App.axaml` loads Semi and Ursa themes. Production uses the same theme pair. The stable Ursa 1.3.0 pin was selected after restoring and building with Avalonia 11.2.1; no Avalonia upgrade was made. Package nuspec metadata declares MIT for Semi.Avalonia 11.2.1, Avalonia.Svg.Skia 11.2.0.2, Irihi.Ursa 1.3.0, and Irihi.Ursa.Themes.Semi 1.3.0. This is metadata for the four direct UI packages, not a complete license review of every transitive dependency.

The canonical root launcher has direct references to the four UI packages so its own `.deps.json` resolves the Desktop UI theme assemblies at runtime. This fixes a runtime-only failure where the root project compiled but omitted Semi/Ursa from its dependency manifest. `dotnet list MarkdownConverter.csproj package --include-transitive` showed no Fluent package in the production graph; `Avalonia.Themes.Simple` remains transitively included. `build-msix/AppX/*.deps.json` are old generated files and can still contain Fluent; packaging source was not changed, and no installer smoke test was performed.

## Baseline direct package pins

Desktop: Avalonia, Avalonia.Desktop, Avalonia.Fonts.Inter, Avalonia.Themes.Fluent and Debug-only Avalonia.Diagnostics 11.2.1; Docnet.Core 2.6.0; PDFsharp 6.2.4.

Core: ClosedXML 0.105.0; DinkToPdf 1.0.8; Docnet.Core 2.6.0; DocumentFormat.OpenXml 3.4.1; HtmlToOpenXml.dll 3.3.1; Markdig 1.3.2; PDFsharp 6.2.4; System.Formats.Asn1, System.IO.Packaging, and System.Text.Json 10.0.2.

The root launcher references Desktop and copies native runtime files. Tests reference Core. All project files disable NuGet audit; audited restore was explicitly enabled for this report.

## Baseline advisories (historical)

| Resolved transitive package | Severity | Advisory | Action |
|---|---|---|---|
| AngleSharp 1.4.0 | Moderate | GHSA-pgww-w46g-26qg | Fix through parent dependency where possible; review HTML parse/serialize paths. |
| System.Security.Cryptography.Pkcs 8.0.1 | High and Moderate | GHSA-846f-f764-76mx; GHSA-2fmv-rv2c-59x7 | Identify parent and patched compatible graph; prioritize remediation. |
| Tmds.DBus.Protocol 0.20.0 | High | GHSA-xrw6-gwf8-vvr9 | Identify parent/platform reachability and patched graph. Also appears in UI spike restore. |

The Phase 1 audited restore and builds emitted 11 repeated warning lines across project references for these advisories. These rows describe the pre-remediation graph.

## Current remediation and audit

| Package | Resolved version | Dependency path | Result |
|---|---:|---|---|
| AngleSharp | 1.5.0 | Direct Core pin and `HtmlToOpenXml.dll` 3.3.1 | Patched for GHSA-pgww-w46g-26qg. DOCX conversion remains the relevant parser path. |
| System.Security.Cryptography.Pkcs | 10.0.13 | Direct Core pin and PDFsharp 6.2.4 | Stable `net10.0` package patched for GHSA-846f-f764-76mx and GHSA-2fmv-rv2c-59x7. |
| System.Formats.Asn1 | 10.0.2 | Direct Core pin; satisfies the Pkcs 10.0.13 dependency | Stable package; no audit advisory reported. |
| Tmds.DBus.Protocol | 0.21.3 | Direct Desktop pin through Avalonia.Desktop → Avalonia.X11 → Avalonia.FreeDesktop | Patched version for GHSA-xrw6-gwf8-vvr9. Reachable on X11/Linux only. |

The `net10.0` dependency graphs were confirmed with `dotnet nuget why MarkdownConverter.sln <package>`. Audited restore command `dotnet restore MarkdownConverter.sln -p:NuGetAudit=true -p:NuGetAuditMode=all -p:NuGetAuditLevel=low -v:minimal` completed without warnings. `dotnet list MarkdownConverter.sln package --vulnerable --include-transitive` reported no vulnerable packages for Core, Desktop, or Tests. The Pkcs 11.0 RC was replaced with the patched stable 10.0.13 release to avoid an unnecessary prerelease dependency.
