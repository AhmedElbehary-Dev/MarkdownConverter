# Phase 0 report

Date: 2026-12-04. Scope: repository audit and clean foundation only.

## Results

- Verified `main` and `origin/main` at `22589b759815bb7413443652d1d8153f48fa82df`; created `feature/v3-semi-workspace` in sibling worktree `C:/Users/Elbehary/source/repos/MarkdownConverter-v3-semi`.
- Preserved the old V3 history by restoring its absent branch ref at last committed state `3b52745`; left `stash@{0}` untouched. Recovered approved spike source from that stash into new worktree.
- Root cause: repository launch configuration builds/starts the root production project, whose `App.axaml` loads FluentTheme and slate/teal palette. It never starts standalone `ui-spike`. The live process was the root `bin/Debug/net10.0/MarkdownConverter.exe` (PID 32104). Not a theme cache or old binary finding; stale build outputs may exist but are not needed to explain the observed UI.
- Spike pins Semi.Avalonia 11.2.1 and Irihi.Ursa 1.3.1-beta11.2.0.1 with Irihi.Ursa.Themes.Semi 1.3.0; compatible with Avalonia 11.2.1 by observed .NET 10 build. No production packages were changed.
- Launched the recovered spike executable from the isolated worktree and inspected a live native Windows capture: charcoal/purple surfaces, grouped sidebar, colored outline icons, six tool cards with metadata tools truthfully unavailable, and green privacy indicator were visible. Source sets the window to fixed 1060×660 DIP. Capture was inspected live and not saved as a repository artifact.
- Audited baseline restore/build/test and spike build outcomes below. Vulnerability advisories are recorded in `dependency-audit.md`.
- Full findings, parity, cleanup, and selective recovery recommendations are in companion documents.

## Verification

| Command | Result |
|---|---|
| `dotnet restore MarkdownConverter.sln -p:NuGetAudit=true -p:NuGetAuditMode=all` | Exit 0; reports AngleSharp 1.4.0 moderate, Pkcs 8.0.1 high/moderate, Tmds.DBus.Protocol 0.20.0 high. |
| `dotnet build MarkdownConverter.sln -c Release --no-restore` | Exit 0; 0 errors, 10 repeated advisory warnings. |
| `dotnet build MarkdownConverter.csproj -c Release --no-restore` | Exit 0; root launcher compiles, 0 errors, 11 repeated advisory warnings. |
| `dotnet run --project tests/MarkdownConverter.Tests/MarkdownConverter.Tests.csproj -c Release --no-build` | Exit 0; all 10 checks passed. PDF check accepts either output or dependency error, so does not prove PDF rendering. |
| Spike audited restore + `dotnet build ui-spike/MarkdownConverter.UiSpike.csproj -c Release --no-restore` | Exit 0; 0 errors, one high Tmds.DBus.Protocol warning. |

## Remaining risks and limits

- No native screenshot/live visual comparison was captured. Source/build prove the prototype is real and compiles, not that a current runtime capture matches pixel-for-pixel.
- The live capture confirms the native visual direction, but no reusable screenshot was saved and no pixel comparison or cross-DPI/platform visual review was performed.
- License metadata and all transitive package advisories need revalidation before shipping Semi/Ursa.
- Old branch's committed functional edits require individual review and tests before recovery; its stashed dirty changes remain preserved and unreviewed.
- Harness coverage does not exercise every workflow, real clipboard, tray, native picker, compression, PDF editor, image export, or packaging.
- Packaging documentation and scripts need reconciliation; no installer/package smoke test was run.
- User-provided required fixed 1060×660 shell differs from old spike dimensions; confirm/update only in Phase 1 with approval.

## Stop gate

Phase 0 is complete. Do not start production UI implementation until this audit is independently reviewed and approved.
