# Nuvokitra V3 consolidated implementation report

Date: 2026-12-05. Branch: `feature/v3-semi-workspace`. Baseline: `59f2ebe65918656fb24bbd00f0ce299cce36d9e3`.

## Completed

- Integrated the approved Nuvokitra identity across the Semi/Ursa workspace, overview, About, window/tray, root and Desktop icons, Windows and Linux display metadata, MSIX artwork, and README. Preserved technical IDs, executable/package identities, app-data paths, update feeds, and release artifact names. The README no longer embeds legacy UI screenshots; the old images remain repository history/artifacts.
- Continued the existing tools refactor without replacing conversion engines or storage: added thumbnail ownership across Reset/Move/disposal, unique image drag identities, immutable operation snapshots, PDF editor busy guards, safer PDF temporary output replacement/process cancellation, truthful raster fallback warnings, and Quick Paste loading/empty states.
- Added Windows sign-in startup to Settings using the existing registry startup mechanism. Added exact GitHub update asset selection and SHA-256 metadata validation. Fixed the AppImage launcher quote and Linux shell script line endings so the scripts parse on Bash.
- Fixed a startup crash discovered after handoff: Avalonia's `ApplicationIcon` entry was available only under its private default-window-icon key, while tray and window markup requested a public `avares://.../app.ico` URI. The approved ICO is now explicitly embedded at that URI as well.
- Updated the three vulnerable dependencies. AngleSharp is 1.5.0; Tmds.DBus.Protocol is 0.21.3; Pkcs is stable 10.0.13 with Asn1 10.0.2. The stable patched Pkcs version is compatible with `net10.0`, avoiding the requested prerelease RC3 while resolving the recorded advisories.
- Updated roadmap, feature parity, dependency audit, review findings, branding records, and the Phase 2.2 report. Metadata Viewer and Metadata Cleaner remain unavailable pending an engine and preservation decision.

## Verification

| Check | Result |
|---|---|
| Audited restore: `dotnet restore MarkdownConverter.sln -p:NuGetAudit=true -p:NuGetAuditMode=all` | Passed |
| Vulnerability query: `dotnet list MarkdownConverter.sln package --vulnerable --include-transitive` | No vulnerable packages reported |
| Solution Release build | Passed, 0 warnings and 0 errors |
| Root launcher Release build | Passed, 0 warnings and 0 errors |
| Regression harness | Passed, all 18 checks |
| Root launcher startup after explicit ICO resource inclusion | Passed; process remained alive for five seconds, then stopped |
| Linux shell syntax (`bash -n`) | Passed for AppImage, DEB, and RPM scripts |
| `git diff --check` | Passed |

## Unverified and unresolved

- Native UI screenshots, per-tool visual rendering, tray restore/exit, hidden-window active-operation warning, taskbar/installed icon appearance, and full native resource lifecycle could not be verified. The native computer-use pipe was unavailable after retries. SEMI-05 remains partial and SEMI-06 awaits native verification.
- No Windows/Linux package was built or installed, and fresh install, upgrade, startup registration in an installed build, and preservation of existing user data were not exercised. Inno Setup is available, but the installer payload/dependencies are incomplete in this checkout; WiX/MakeAppx and Linux package builders are unavailable.
- Flatpak metadata still has `runtime-version` and `base-version` set to `2.1.1`; validate and correct against an actual supported Flatpak runtime before release. No Snap manifest/source exists. The failed GitHub release run has no jobs or retained logs, so its cause is unresolved and the AppRun defect is not attributed as its cause.
- The old screenshots under `img/` show the previous UI and are no longer embedded by README. Replace them only after native screenshots are captured.

## Suggested review boundaries

1. Branding, packaging metadata, generated artwork, and documentation.
2. Workspace/tools lifecycle and UI adjustments with the focused regression checks.
3. Dependency remediation and updater/package hardening.

No commit, push, merge, release version change, tag, or publication was performed. Stop here for independent review; native verification and packaging risks remain open.

## Quick Paste and History correction follow-up

On the requested `57a086521b1ff67eec8dfdfc3bb7ab06e44d6cf5` baseline, Quick Paste now separates the selected row from the loaded editor document, validates safe index entries, preserves corrupt indexes, permits stale-entry removal, confirms note deletion, prevents export after save failure, avoids note/export filename collisions, and cleans temporary files. The dedicated History route provides All Activity and Saved Notes, local JSON operation history, newest-first/search/tool filters, open/load/folder actions and record removal without deleting output files. Successful operations are recorded from Markdown single/batch conversion, Quick Paste save/update/export, Image to PDF, PDF Compressor and PDF Editor. Existing Quick Paste location, IDs and JSON schema remain intact.

New focused harness checks cover storage lifecycle/restart/backward compatibility/corruption/stale and unsafe paths, duplicate titles, loaded-document identity, failed-save export blocking, export collision/cleanup, confirmed stale deletion/busy protection, activity search/filter/open/folder/removal, Markdown batch recording, and image/PDF tool success logging. All **29 checks** pass. `dotnet build MarkdownConverter.sln -c Release` and `dotnet build MarkdownConverter.csproj -c Release --no-restore` both pass with zero warnings/errors. `git diff --check` passes.

Native UI actions and Avalonia binding diagnostics could not be run: the Computer Use native pipe returned `The system cannot find the file specified`. Quick Paste Load/Delete/Save/Save & Export, History search/navigation/refresh therefore remain unverified in the actual Windows UI. HIS-01 through HIS-08 code/test dispositions are listed in `review-findings.md`.
