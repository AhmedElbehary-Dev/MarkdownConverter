# Dependency audit

Baseline restore used .NET SDK 10.0.401 on Windows x64, with `NuGetAudit=true` and `NuGetAuditMode=all`. Baseline target is `net10.0`; Desktop directly pins Avalonia 11.2.1 and Fluent theme 11.2.1. Spike build uses the exact recovered pins below and succeeds.

## Approved Semi/Ursa spike pins

| Package | Version | Audit result |
|---|---:|---|
| Avalonia | 11.2.1 | Matches baseline Avalonia version. |
| Avalonia.Desktop | 11.2.1 | Matches baseline. |
| Avalonia.Themes.Fluent | 11.2.1 | Included in spike project but not loaded in spike application resources; remove only after compatibility/design review. |
| Semi.Avalonia | 11.2.1 | Exact Semi theme package; compatible with Avalonia 11.2.1 by version alignment; spike builds. |
| Avalonia.Svg.Skia | 11.2.0.2 | SVG rendering package; spike builds. |
| Irihi.Ursa | 1.3.1-beta11.2.0.1 | Beta package; builds with Avalonia 11.2.1. Keep exact pin for prototype recovery; review prerelease risk before production adoption. |
| Irihi.Ursa.Themes.Semi | 1.3.0 | Semi theme integration; builds with the recovered Ursa pin. |

The spike's `App.axaml` loads `SemiTheme` and `Ursa.Themes.Semi/SemiTheme`; production `App.axaml` loads FluentTheme. The spike project also references FluentTheme, but the app source does not load `FluentTheme`. Compatibility evidence is a successful Windows .NET 10 Release build, not a full platform matrix. NuGet metadata for Semi.Avalonia 11.2.1, Irihi.Ursa 1.3.1-beta11.2.0.1, and Irihi.Ursa.Themes.Semi 1.3.0 declares MIT; recheck the full transitive license inventory before shipping. This phase made no package changes.

## Baseline direct package pins

Desktop: Avalonia, Avalonia.Desktop, Avalonia.Fonts.Inter, Avalonia.Themes.Fluent and Debug-only Avalonia.Diagnostics 11.2.1; Docnet.Core 2.6.0; PDFsharp 6.2.4.

Core: ClosedXML 0.105.0; DinkToPdf 1.0.8; Docnet.Core 2.6.0; DocumentFormat.OpenXml 3.4.1; HtmlToOpenXml.dll 3.3.1; Markdig 1.3.2; PDFsharp 6.2.4; System.Formats.Asn1, System.IO.Packaging, and System.Text.Json 10.0.2.

The root launcher references Desktop and copies native runtime files. Tests reference Core. All project files disable NuGet audit; audited restore was explicitly enabled for this report.

## Current advisories

| Resolved transitive package | Severity | Advisory | Action |
|---|---|---|---|
| AngleSharp 1.4.0 | Moderate | GHSA-pgww-w46g-26qg | Fix through parent dependency where possible; review HTML parse/serialize paths. |
| System.Security.Cryptography.Pkcs 8.0.1 | High and Moderate | GHSA-846f-f764-76mx; GHSA-2fmv-rv2c-59x7 | Identify parent and patched compatible graph; prioritize remediation. |
| Tmds.DBus.Protocol 0.20.0 | High | GHSA-xrw6-gwf8-vvr9 | Identify parent/platform reachability and patched graph. Also appears in UI spike restore. |

The audited baseline solution restore/build emitted 10 repeated project warning lines across these advisories. `dotnet package list --include-transitive --vulnerable` confirmed these three package IDs. Do not perform bulk updates; use isolated package changes and regression tests. No license or vulnerability status is claimed for packages beyond this observed audit.
