# Phase 2 Review Findings

Date: 2026-12-05. Reviewed baseline: `29629420e99bacde87c3e56fd8b861ebc8298543`.

This file preserves the independent review IDs and records the owner-confirmed mappings and Phase 2.2 dispositions. Earlier Phase 2.1 documents mapped several IDs incorrectly; BRAND-04 covers correction of those mappings. Historical implementation and verification limits remain recorded in `phase-2.1-report.md` and `phase-2-report.md`.

## SEMI findings

- **SEMI-01 — Fixed window dimensions: resolved.** Window dimensions remain fixed in code.
- **SEMI-02 — Thumbnail disposal: corrected in code and regression tested.** Image and PDF thumbnail owners reconcile collection changes, dispose removed resources on Reset, preserve resources on Move, and dispose remaining resources with the view. Native high-volume visual/memory verification remains pending.
- **SEMI-03 — Stable window ownership: resolved in code.**
- **SEMI-04 — Workspace scrolling: resolved in code.**
- **SEMI-05 — Active-operation shutdown: partially resolved; runtime verification pending.** Code guard is present; verify app behavior while operations run. This environment could not provide native window/tray automation.
- **SEMI-06 — Hidden tray warning: corrected in code; native verification pending.** The owner window is restored/activated before the active-operation warning; verify tray behavior natively. This environment could not provide native window/tray automation.
- **SEMI-07 — Missing Phase 2 documentation: resolved.** Phase reports and review documentation are present.

## BRAND findings

- **BRAND-01 — Missing remote audit documents: resolved.**
- **BRAND-02 — Missing branding inventory: resolved.**
- **BRAND-03 — Pixel-level asset consistency: verified.** Source artwork regions compare byte-for-byte at the documented bounds and pixel hash.
- **BRAND-04 — Incorrect review finding mappings: corrected during Phase 2.2.** This file and every affected report now use the owner-confirmed mapping.
- **BRAND-05 — Malformed asset inventory Markdown: corrected during Phase 2.2.** Literal escaped newline separators were replaced with Markdown line breaks; Windows paths and content are preserved.

## Release readiness follow-up

- **Dependencies — patched and audited.** AngleSharp 1.5.0, Tmds.DBus.Protocol 0.21.3, and stable System.Security.Cryptography.Pkcs 10.0.13 / System.Formats.Asn1 10.0.2 restore without NuGet advisories. The Pkcs stable package was chosen over the listed RC3 because the approved net10-compatible stable patch is available.
- **Packaging — partially verified.** Linux shell scripts pass `bash -n`. Flatpak metadata still declares runtime/base version `2.1.1`, and no Snap packaging source or manifest is present; platform packages were not built or installed.
- **Workflow — unresolved.** The failed GitHub release run has no jobs or retained logs. The corrected AppRun quoting issue is not confirmed as the cause.
- **Native verification — unverified.** Native screenshots, taskbar/tray behavior, installed icons, install/upgrade behavior, and hidden-window shutdown warnings were not verified. README no longer embeds the old screenshots; the image files remain historical repository artifacts.

## HIS findings

The eight HIS items below are the disposition mapping for the Quick Paste and workspace History correction request. Code and isolated-storage harness coverage are complete for the listed behaviors. Native UI/binding verification remains unverified because the Computer Use native pipe could not be reached (`The system cannot find the file specified`).

- **HIS-01 — Quick Paste hosted command bindings: resolved in code.** Load/Delete now bind to the hosted `QuickPasteView` model. Avalonia markup compiles; native binding diagnostics and button interaction remain unverified.
- **HIS-02 — Selected row versus loaded note identity: resolved and regression tested.** Selection does not alter `LoadedEntryId`; save updates only the document loaded in the editor. `QuickPasteViewModel_SelectionDoesNotChangeLoadedDocumentIdentity` passes.
- **HIS-03 — Stale, missing, corrupt, and unsafe Quick Paste data: resolved and regression tested.** Missing files are marked and load gracefully; stale rows can be deleted after confirmation; malformed or traversal entries are rejected without altering the index or external files. `QuickPasteStorage_StaleEntriesRemainRemovableAndCorruptionIsPreserved` and `QuickPasteStorage_RejectsUnsafeIndexedPaths` pass.
- **HIS-04 — Quick Paste persistence and filename/temp safety: resolved and regression tested.** Existing path, IDs and serialized fields remain compatible; index and note writes use sibling temporary files with cleanup; unique names avoid collisions; restart coverage passes. `QuickPasteStorage_SaveLoadUpdateExportDeleteAndRestart` passes.
- **HIS-05 — Save & Export failure, collision, and refresh behavior: resolved and regression tested.** Failed save stops before folder selection/export; output names avoid existing files; temporary Markdown is cleaned; successful saves, updates, exports refresh and log. `QuickPasteViewModel_SaveFailureStopsSaveAndExport` and `QuickPasteViewModel_SaveAndExportRefreshesHistoryWithoutOverwriting` pass.
- **HIS-06 — Dedicated History route and Saved Notes: resolved in code and model tested.** History no longer aliases Quick Paste; Saved Notes reads the existing index without migration and loads via the preserved note ID. `HistoryViewModel_SearchToolFilterAndMissingRecords` passes.
- **HIS-07 — Successful operation recording: resolved in code and regression tested.** Markdown batch entries, Quick Paste save/update/export, Image to PDF, PDF Compressor, and PDF Editor write only after successful output. `OperationHistory_RecordsMarkdownBatchPerSuccessfulFile`, `QuickPasteViewModel_SaveAndExportRefreshesHistoryWithoutOverwriting`, and `OperationHistory_RecordsImagePdfCompressorAndEditorSuccess` pass.
- **HIS-08 — Search, tool filter, stale outputs, open/folder/remove and safe deletion: resolved in code and model tested.** Activity is newest first; missing outputs remain removable; operation removal never deletes user files; note deletion is distinct and confirmed. `HistoryViewModel_SearchToolFilterAndMissingRecords` and `OperationHistory_PersistsAndRemovalNeverDeletesOutput` pass. Native UI checks remain pending.

## Gate

Phase 2.2 prepares approved assets and their evidence only. Native tray and active-operation lifecycle checks remain outstanding unless separately performed on the target OS. Do not begin Phase 2.3 before independent review of the Phase 2.2 report.
