# Phase 2.1 — Audit Reconciliation and Review Corrections

Date: 2026-12-05. Target: `feature/v3-semi-workspace`, reviewed base `314284e07766d70bc9df7a99bc1dc4c2c5f32c79`. No production brand assets or branding strings were changed.

## Reconciliation

The original audit worktree `codex/nuvokitra-audit` is at `c19f034` and contains six untracked audit documents, no commits. The development branch advanced to `314284e` and is clean before this task. Audit material has been refreshed against `314284e` and written here; no source or Phase 2 commit was merged or overwritten. The committed `314284e` includes Overview dashboard, reusable `ToolCard`, active-operation guards, and tray exit protection.

## Phase 2 implementation and review dispositions

Phase 2 adds the Overview dashboard with four enabled tool cards and two explicitly unavailable metadata cards; reusable `ToolCard`; stable primary-window ownership for dialogs/file pickers; and active-operation state across Markdown conversion, Quick Paste, Image to PDF, PDF compression and PDF editing. Cached hosted views preserve state. Existing navigation, conversion engines, Quick Paste path/schema and technical identities remain.

The requested review IDs SEMI-01 through SEMI-07 and BRAND-01 through BRAND-03 were not present in either worktree's tracked documents or commit messages, so their original review wording cannot be reconstructed. Disposition below is based on the named implementation and this reconciliation; it is not represented as the independent reviewer's original finding text.

| ID | Disposition |
|---|---|
| SEMI-01 | Addressed in code, native result pending: when tray Exit finds active work, restore/activate the main window before its modal warning; idle exit does not briefly show the window. Native validation was interrupted by user Escape. |
| SEMI-02 | Addressed in Phase 2: shared Overview `ToolCard` component uses existing Semi/Ursa theme tokens and colored tool SVGs. |
| SEMI-03 | Addressed: four available cards navigate to their tools; Metadata Viewer and Cleaner are disabled and labeled “Coming Soon.” |
| SEMI-04 | Addressed: card `AutomationProperties.Name` is bound to title; keyboard/native accessibility validation remains. |
| SEMI-05 | Addressed: unavailable tools do not navigate, and their availability is shown in description/badge. |
| SEMI-06 | Addressed: Overview uses a three-column/two-row dashboard and local-processing statement; native DPI/visual review remains. |
| SEMI-07 | Addressed: explicit Exit checks operation state across cached hosted view models; harness covers active/idle guard. Tray restore and active-operation warning still require native validation. |
| BRAND-01 | Addressed by audit: public display identity is classified separately from technical identifiers; production UI unchanged. |
| BRAND-02 | Addressed by audit: approved archive/hash, dimensions, alpha and mark consistency documented; no assets modified or integrated. |
| BRAND-03 | Addressed by compatibility plan: preserve project/assembly/namespace/executable, app data/schema, package IDs, upgrade IDs, feed and release artifact contracts. Integration verification remains pending. |

## Tray exit warning investigation

`TrayIconViewModel.ExitApp` called `RequestExplicitExitAsync` while the owner window could be hidden. That method shows `MessageDialogWindow` as a modal dialog owned by the main window. Visibility of a dialog whose owner is hidden was uncertain and could make the active-operation warning invisible. When active work is found, the guard path now shows, normalizes and activates the main window before the modal warning. Idle exit still shuts down directly. The modal message remains and shutdown still aborts while any cached view model reports active work. This is a narrow lifecycle correction, not a branding change. Regression harness passes the guard's active and idle cases. Native tray restoration, explicit exit and active operation protection were not verified: Computer Use was stopped with Escape. Do not claim native validation.

## Approved asset verification

Archive SHA-256 matches expected `24401852fbac2f8211225dbc2ac875cbc20f9eef350fb6008ffbc4cc8910ae93`; ZIP CRC/integrity passed; exact four PNG entries and dimensions are recorded in `asset-inventory.md`; all four are RGBA with fully transparent pixels. Pixel comparison confirmed the embedded mark matches `brand_mark.png` exactly after aligning at a 20 px upward offset. No asset was modified or integrated.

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
