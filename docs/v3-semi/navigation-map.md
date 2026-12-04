# Navigation map

All routes render in the primary fixed-size `UrsaWindow` through its cached content host.

| Sidebar item | Route | View/state | Availability |
|---|---|---|---|
| Overview | `overview` | Phase 2 notice | Available |
| Markdown Converter | `markdown` | `MarkdownConverterView` with `MainViewModel` | Available |
| Quick Paste | `quickpaste` | `QuickPasteView` | Available |
| Image to PDF | `imagepdf` | `ImageToPdfView` | Available |
| PDF Compressor | `compressor` | `PdfCompressorView` | Available |
| PDF Editor | `pdfeditor` | `PdfEditorView` | Available |
| Metadata Viewer | `metadata-viewer` | None | Disabled; not implemented |
| Metadata Cleaner | `metadata-cleaner` | None | Disabled; not implemented |
| History | `history` | Reuses the `quickpaste` page key/view | Available |
| Settings | `settings` | Explicit unavailable notice | Not implemented |

PDF Editor's Image-to-PDF and Compressor actions call the shell navigation callback. The `history` route has its own history entry and breadcrumb title while reusing the Quick Paste view model and data.

`WorkspaceNavigationState` stores the actual route sequence, ignores a repeated current route, truncates forward entries when navigation branches after Back, and rejects no valid route on its own. The window validates availability before page creation, caches each page by page key, catches page creation failures, leaves the current page intact, and shows an error notification. Back changes history position; the Workspace breadcrumb navigates to Overview. Header title, breadcrumb, back-enabled state, and active sidebar button update together.

Cached pages preserve in-memory state between visits. On application window closure, disposable cached pages are disposed and the cache is cleared. Image and PDF thumbnail bitmaps are also disposed as their collection entries are removed. Tests: `WorkspaceNavigationState_PreservesHistoryAndIgnoresRepeatedRoute` and `WorkspaceNavigationState_TruncatesForwardHistoryAfterBranch`.
