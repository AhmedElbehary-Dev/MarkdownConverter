# Phase 2.1 — Audit Reconciliation and Review Corrections

Date: 2026-12-05. Target: `feature/v3-semi-workspace`, reviewed base `314284e07766d70bc9df7a99bc1dc4c2c5f32c79`. No production brand assets or branding strings were changed.

## Reconciliation

The original audit worktree `codex/nuvokitra-audit` is at `c19f034` and contains six untracked audit documents, no commits. The development branch advanced to `314284e` and is clean before this task. Audit material has been refreshed against `314284e` and written here; no source or Phase 2 commit was merged or overwritten. The committed `314284e` includes Overview dashboard, reusable `ToolCard`, active-operation guards, and tray exit protection.

## Phase 2 implementation and review dispositions

Phase 2 adds the Overview dashboard with four enabled tool cards and two explicitly unavailable metadata cards; reusable `ToolCard`; stable primary-window ownership for dialogs/file pickers; and active-operation state across Markdown conversion, Quick Paste, Image to PDF, PDF compression and PDF editing. Cached hosted views preserve state. Existing navigation, conversion engines, Quick Paste path/schema and technical identities remain.

At the time of this report, the independent review IDs and their original wording were not present in the tracked documents or commit messages. The owner later supplied the canonical finding headings and dispositions in the Phase 2.2 authorization. The earlier mapping below was incorrect and is superseded by the corrected mapping recorded in `../v3-semi/review-findings.md` and `phase-2.2-report.md`.

| ID | Disposition |
|---|---|
| SEMI-01 — Fixed window dimensions | Resolved. |
| SEMI-02 — Thumbnail disposal | Deferred to relevant tool phases. |
| SEMI-03 — Stable window ownership | Resolved in code. |
| SEMI-04 — Workspace scrolling | Resolved in code. |
| SEMI-05 — Active-operation shutdown | Partially resolved; runtime verification pending. |
| SEMI-06 — Hidden tray warning | Corrected in code; native verification pending. |
| SEMI-07 — Missing Phase 2 documentation | Resolved. |
| BRAND-01 — Missing remote audit documents | Resolved. |
| BRAND-02 — Missing branding inventory | Resolved. |
| BRAND-03 — Pixel-level asset consistency | Verified. |
| BRAND-04 — Incorrect review finding mappings | Corrected during Phase 2.2. |
| BRAND-05 — Malformed asset inventory Markdown | Corrected during Phase 2.2. |

## Tray exit warning investigation

`TrayIconViewModel.ExitApp` called `RequestExplicitExitAsync` while the owner window could be hidden. That method shows `MessageDialogWindow` as a modal dialog owned by the main window. Visibility of a dialog whose owner is hidden was uncertain and could make the active-operation warning invisible. When active work is found, the guard path now shows, normalizes and activates the main window before the modal warning. Idle exit still shuts down directly. The modal message remains and shutdown still aborts while any cached view model reports active work. This is a narrow lifecycle correction, not a branding change. Regression harness passes the guard's active and idle cases. Native tray restoration, explicit exit and active operation protection were not verified: Computer Use was stopped with Escape. Do not claim native validation.

## Approved asset verification

Archive SHA-256 matches expected `24401852fbac2f8211225dbc2ac875cbc20f9eef350fb6008ffbc4cc8910ae93`; ZIP CRC/integrity passed; exact four PNG entries and dimensions are recorded in `asset-inventory.md`; all four are RGBA with fully transparent pixels. The Phase 2.2 source verification compares raw RGBA bytes at master bounds `(64,84,1127,1106)` and lockup bounds `(64,64,1127,1086)`, with pixel SHA-256 `254eef5e2bf35e8b9270c800a0ad7a8ab305711a7c74a48fe79ddeb6922abe7b`. No asset was modified during Phase 2.1.

## Build and regression evidence

| Check | Result |
|---|---|
| `dotnet build MarkdownConverter.sln -c Release` | Passed, 0 warnings, 0 errors. |
| `dotnet build MarkdownConverter.csproj -c Release` | Passed, 0 warnings, 0 errors. |
| `dotnet run --project tests/MarkdownConverter.Tests/MarkdownConverter.Tests.csproj -c Release --no-build` | Passed; all 14 harness checks, including active-operation guard active/idle cases. |
| Native tray restore / exit / warning | Not verified; Computer Use interrupted by physical Escape. |

## Compatibility, risk and gate

No project, namespace, assembly, repository, package identity, storage path, Quick Paste schema, update feed, artifact name, version, approved asset or production brand string was changed. `dotnet` builds can produce ignored `bin/obj` outputs only. Packaging upgrade, updater asset selection, seeded user-data upgrade, native taskbar/tray rendering and Linux desktop behavior remain unverified. Preserve known security findings from `docs/v3-semi/dependency-audit.md`.

Rollback for the lifecycle correction: revert the small tray-owner restore/activation change; active-operation guard remains in place. Audit docs can be reverted independently. Branding integration remains gated on independent review of this report and the Phase 2 findings, then separate owner approval for Phase 2.2.

Proposed commit message: `docs: reconcile Phase 2.1 Nuvokitra branding audit` (keep the tray lifecycle correction in a separate code commit).
