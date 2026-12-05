# Feature parity matrix

Baseline behavior to retain when routes are moved. “Present” is based on code inspection; it does not imply end-to-end validation.

| Capability | Baseline status | Evidence / gap | Direction |
|---|---|---|---|
| Markdown PDF/DOCX/XLSX | Present | Core pipeline and `MainViewModel`; harness covers basic XLSX and PDF-or-dependency-error case only. | Preserve options, batch behavior, overwrite and output path semantics. |
| Multi-file/drag and drop | Present | Desktop main window and view model. | Preserve validation, ordering and per-file outcomes. |
| Quick Paste | Present; corrected | Hosted view commands now bind to `QuickPasteView`; selected row and loaded document IDs are independent. Save/update/export/delete refresh the compatible index; stale/missing notes remain removable. | Preserve clipboard autofill, existing `MarkdownConverterPro/QuickPaste` path, IDs and JSON schema. Native Load/Delete/Save/Save & Export checks remain pending. |
| Workspace History | Implemented | Separate hosted History page with All Activity and Saved Notes, local JSON operation records, search/tool filters/newest-first ordering, open/load/folder actions, stale output status, and non-destructive activity removal. | Record only successful conversions/exports. Quick Paste note deletion is separate and confirmed. Native search/navigation/refresh checks remain pending. |
| PDF page editing | Present | Core editor service/view model and separate window. | Preserve all page operations; review thumbnail ownership/disposal. |
| Image-to-PDF | Present | Service/view model/window; formats above. | Preserve picker filters, ordering and output; assess rotate/reorder changes from old branch. |
| PDF compression | Present | Service/view model/window. Ghostscript preferred, raster fallback may lose semantics. | Presets and save/replace behavior retained; successful raster fallback is now disclosed with affected semantics. |
| Tray/lifecycle | Present | Main window hides on close, tray has show/Quick Paste/exit; minimized startup support. | Preserve close vs explicit exit and unavailable-tray behavior. |
| About/updater | Present | About window and update service. | Preserve version/update function; review network disclosure and verification. |
| Settings | Partial/unclear | Windows startup manager was present; other preference capabilities were absent. | Settings exposes existing Windows sign-in startup registration; unsupported sign-in startup is marked unavailable elsewhere. |
| Metadata Viewer/Cleaner | Absent | No engine or metadata services found. | Defer to approved engine spike. |
| Central navigation/breadcrumb/state | Absent on clean baseline | Separate windows, no hosted tool-view navigation. Old branch has partial navigation state. | Implement only after shell design approval. |

See baseline harness limits in `phase-0-report.md`; no capability should be advertised as fully tested based only on this matrix.

## Phase 2 workspace status

- Overview routes to four implemented tools through reusable cards. Metadata Viewer and Cleaner remain visibly unavailable and do not navigate.
- PDF Editor remains a sidebar route as required.
- Cached hosted views preserve state. Image-to-PDF, PDF Compressor, and PDF Editor use a stable primary-window owner for dialogs and file pickers.
- Explicit tray exit is blocked while any hosted file operation is active. Closing the main window hides to tray and lets work continue.
- The root page host has no outer scroll surface. Long image/PDF lists and editors retain page-owned bounded scrolling.
