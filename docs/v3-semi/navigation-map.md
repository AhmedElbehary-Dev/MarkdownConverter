# Navigation map

All routes render in the primary fixed 1060×660 DIP `UrsaWindow` through its cached content host. The host has no universal outer scroll viewer; bounded pages own their list/editor scrolling. Sidebar navigation fits without its own scrollbar.

| Sidebar item | Route | View/state | Availability |
|---|---|---|---|
| Overview | `overview` | `OverviewDashboardView`; six reusable tool cards | Available |
| Markdown Converter | `markdown` | `MarkdownConverterView` with `MainViewModel` | Available |
| Quick Paste | `quickpaste` | `QuickPasteView` | Available |
| Image to PDF | `imagepdf` | `ImageToPdfView` | Available |
| PDF Compressor | `compressor` | `PdfCompressorView` | Available |
| PDF Editor | `pdfeditor` | `PdfEditorView` | Available |
| Metadata Viewer | `metadata-viewer` | None | Disabled; not implemented |
| Metadata Cleaner | `metadata-cleaner` | None | Disabled; not implemented |
| History | `history` | Reuses the `quickpaste` page key/view | Available |
| Settings | `settings` | Explicit unavailable notice | Not implemented |

Overview displays exactly six cards, in order: Markdown Converter, Quick Paste, Image to PDF, PDF Compressor, Metadata Viewer, and Metadata Cleaner. PDF Editor remains in the sidebar. The four available cards route through the centralized `NavigateTo` callback. Metadata cards are disabled and labeled Coming Soon. The dashboard owns its welcome heading and does not repeat the shell breadcrumb/page title. Its local-processing note does not claim network activity is disabled.

PDF Editor's Image-to-PDF and Compressor actions call the shell navigation callback. The `history` route has its own history entry and breadcrumb title while reusing the Quick Paste view model and data.

`WorkspaceNavigationState` stores the actual route sequence, ignores a repeated current route, truncates forward entries when navigation branches after Back, and rejects no valid route on its own. The window validates availability before page creation, caches each page by page key, catches page creation failures, leaves the current page intact, and shows an error notification. Back changes history position; the Workspace breadcrumb navigates to Overview. Tool-card and sidebar navigation share this route path.

Cached pages preserve in-memory state between visits. Image-to-PDF, PDF Compressor, and PDF Editor receive a stable main-window owner provider; dialogs and pickers do not depend on a page remaining attached to the content host. On application shutdown, disposable pages are disposed only after the explicit-exit guard confirms all hosted operations are idle. Closing the window still hides to tray. Tests cover navigation history and active/idle `ActiveOperationGuard` cases.
