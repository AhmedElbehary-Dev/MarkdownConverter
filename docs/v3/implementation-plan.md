# MarkdownConverter V3 — implementation plan

Phase 0 investigation only. No product code, package reference, version, UI or packaging change is authorized by this document. Estimated effort is relative and will be refined at each approved phase.

## Recommended sequence

| Phase | Size | Scope and likely files | Test strategy / acceptance | Rollback |
|---|---|---|---|---|
| 0 — investigation (current) | M | `docs/v3/codebase-audit.md`, `dependency-audit.md`, `implementation-plan.md`, `feature-parity-matrix.md`; user-supplied screenshot evidence | Baseline commands recorded with exit codes; audit evidence tied to source; owner reviews findings and scope. | Revert only these new audit documents if rejected. Preserve the five pre-existing Image-to-PDF edits. |
| 1 — visual system and shell | L | `src/MarkdownConverter.Desktop/App.axaml`, `MainWindow.axaml/.cs`, new shell/nav/card/page controls and view models, tests, `docs/v3/design-system.md`, `navigation-map.md`, `visual-acceptance.md` | Implement actual dashboard controls against the supplied 1536×1024 image; use native Avalonia desktop captures at 1536×1024/100% and 1366×768/1024×720, plus 125%/150% DPI; overlay/diff and accessibility/keyboard review. Maintain real access to all current tools. Owner approves any PDF Editor route deviation. | Keep dashboard/shell in a reversible feature branch; restore the previous MainWindow route if visual or workflow gate fails. No data migration. |
| 2 — migrate existing tool workflows | L | Existing `MainViewModel`, Quick Paste, PDF Editor, Image-to-PDF, Compressor view models/services; Desktop `UI/**`, `IUiPlatformServices`, tray and navigation composition; regression harness | Port one workflow at a time. Exercise all Markdown formats/options, Quick Paste persistence/clipboard/history, PDF page operations, image ordering/export, compressor quality/fallback, tray/minimize/exit. Open outputs with independent parsers/viewers. Keep the Image-to-PDF user edits and integrate them explicitly. | Route back to original tool windows per workflow until its parity gate passes. Keep Quick Paste paths/schema compatible; avoid destructive migration. |
| 3 — metadata engine spike / ADR | M | New `docs/v3/metadata-engine-adr.md`, `metadata-spike-report.md`, legal fixtures under `tests/Fixtures/Metadata/`; no broad UI feature claim | Compare ExifTool and managed alternatives for read/write/selective deletion/formats/license/runtime/preservation. Test JPEG, PNG and WebP copies; verify source hash, image payload, dimensions, orientation, ICC/alpha and exact before/after tags. Test provenance cases and missing engine. Owner approves engine, supported formats, packaging and C2PA policy before Core implementation. | Spike is isolated in docs/fixture tooling; discard prototype artifacts without changing app data or shipping packages. |
| 4 — metadata Core | L | `src/MarkdownConverter.Core` metadata models/service/runner interfaces and ViewModels; Desktop process adapter/composition; fake-runner and integration tests; pinned runtime packaging files | Unit tests for parser, allowlist, validation, plans, collisions, cancellation and cleanup; integration on pinned engine and synthetic fixtures. Never modify original by default; save staged copy, reopen/verify, publish atomically; preserve signed provenance by default. | Keep feature behind unavailable capability until engine and integration tests pass. Remove service composition without affecting existing conversion paths. |
| 5 — metadata UI | L | New Viewer/Editor/Cleaner controls routed from two existing dashboard cards; shared UI resources; `docs/v3/visual-qa/**` | Test every live control/state with real engine and fixtures; compare screenshots to approved reference at target/smaller sizes; keyboard/screen-reader review. No seventh card or false completeness claims. | Remove metadata navigation entries or show a truthful unavailable state while keeping existing tools working. |
| 6 — dependency, security, packaging readiness | L | `.csproj` files, CI/release workflow, packaging scripts/manifests, `PACKAGING.md`, README, third-party notices/privacy/help docs | Clean Windows/Linux/macOS CI; package-specific install/launch; smoke tests EXE/MSIX/ZIP/DEB/RPM/AppImage as supported; offline/local behavior, updater policy, Quick Paste upgrade retention, native hash and license review. Report generated vs installed/tested packages separately. | Revert isolated dependency/packaging changes; retain prior published package identifiers/upgrade paths. No tag/release until explicit approval. |

## Cross-cutting acceptance gates

- Keep .NET 10, Avalonia/MVVM, Core free of Avalonia, the existing launcher/publish graph, app identity, package IDs and user data locations.
- Restore NuGet audit; address/adjudicate advisory findings before release. Avoid bulk updates. Record third-party notices and hashes for native payloads.
- Keep local document/image processing offline. Explicitly disclose updater network behavior and expose owner-approved control; do not claim “no network” without verification.
- Preserve each workflow’s actual behavior before altering architecture. Every button/control must run a real operation; no placeholder tool cards.
- Dashboard card order and six-card composition must match the approved reference. Preserve PDF Editor with a secondary route approved by the owner.
- Metadata operations write to a copy by default, verify the result and accurately report residual/unsupported/provenance data. Do not claim generic “remove all” or authenticity verification.
- Stop at each phase for owner approval. Do not commit, push, tag, publish or change version without separate authorization.

## Open design/technical decisions before implementation

1. Approve a secondary PDF Editor navigation location outside the six dashboard cards.
2. Approve updater network disclosure and a user control to disable checks/downloads.
3. Approve metadata engine and exact formats only after spike evidence.
4. Define provenance policy: preserve signed C2PA credentials and attribution by default; editing can invalidate signatures; no forgery or “undetectable” claim.
5. Confirm the target evidence location and host capture method for repeatable 1536×1024/100% DPI screenshots. The user-supplied baseline screenshots are outside the repository and have been hashed in the audit.

## Current Phase 0 changes and checks

New Phase 0 artifacts are the four reports (`codebase-audit.md`, `dependency-audit.md`, `implementation-plan.md`, `feature-parity-matrix.md`), the copied approved reference at `docs/design/references/approved-dashboard-reference.png`, and the three owner-supplied screenshots under `docs/v3/visual-baseline/`. No product code or package files are changed. Baseline commands/outcomes are recorded in `codebase-audit.md`. No commit was made.
