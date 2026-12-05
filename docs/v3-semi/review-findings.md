# Phase 2 Review Findings

Date: 2026-12-05. Reviewed baseline: `29629420e99bacde87c3e56fd8b861ebc8298543`.

This file preserves the independent review IDs and records the owner-confirmed mappings and Phase 2.2 dispositions. Earlier Phase 2.1 documents mapped several IDs incorrectly; BRAND-04 covers correction of those mappings. Historical implementation and verification limits remain recorded in `phase-2.1-report.md` and `phase-2-report.md`.

## SEMI findings

- **SEMI-01 — Fixed window dimensions: resolved.** Window dimensions remain fixed in code.
- **SEMI-02 — Thumbnail disposal: deferred.** Address in the relevant tool phases.
- **SEMI-03 — Stable window ownership: resolved in code.**
- **SEMI-04 — Workspace scrolling: resolved in code.**
- **SEMI-05 — Active-operation shutdown: partially resolved; runtime verification pending.** Code guard is present; verify app behavior while operations run.
- **SEMI-06 — Hidden tray warning: corrected in code; native verification pending.** The owner window is restored/activated before the active-operation warning; verify tray behavior natively.
- **SEMI-07 — Missing Phase 2 documentation: resolved.** Phase reports and review documentation are present.

## BRAND findings

- **BRAND-01 — Missing remote audit documents: resolved.**
- **BRAND-02 — Missing branding inventory: resolved.**
- **BRAND-03 — Pixel-level asset consistency: verified.** Source artwork regions compare byte-for-byte at the documented bounds and pixel hash.
- **BRAND-04 — Incorrect review finding mappings: corrected during Phase 2.2.** This file and every affected report now use the owner-confirmed mapping.
- **BRAND-05 — Malformed asset inventory Markdown: corrected during Phase 2.2.** Literal escaped newline separators were replaced with Markdown line breaks; Windows paths and content are preserved.

## Gate

Phase 2.2 prepares approved assets and their evidence only. Native tray and active-operation lifecycle checks remain outstanding unless separately performed on the target OS. Do not begin Phase 2.3 before independent review of the Phase 2.2 report.
