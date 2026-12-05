# Implementation roadmap

Each phase ends with separate review and owner approval before the next begins.

| Phase | Scope | Gate |
|---|---|---|
| 0 | Audit, clean baseline, evidence and recovery plan | Independent review of this report; no redesign work. |
| 1 | Semi/Ursa design system and single-window workspace shell, 1060×660 DIP, native chrome, persistent sidebar, centralized navigation/back/breadcrumbs, hosted views and state ownership | Native visual evidence, keyboard/navigation/resource-lifetime review. |
| 2 | Overview dashboard and shared workspace corrections | Implemented; independent review required before Phase 3. |
| 3 | Markdown Converter | Existing option/output parity and regression review. |
| 4 | Quick Paste and History | Storage/clipboard/history parity and state retention review. |
| 5 | Image to PDF | Format/order/rotation/output review. |
| 6 | PDF Compressor | Output quality, truthful fallback, failure-safe behavior. |
| 7 | PDF Editor | Page-operation parity and thumbnail disposal review. |
| 8 | Settings and existing functionality regression | Full workflow parity and lifecycle review. |
| 9 | Metadata Viewer and Cleaner | Requires approved engine, formats, preservation and packaging decision. |
| 10 | Security, performance, packaging, release readiness | Cross-platform package and advisory review; no release without separate authorization. |

Phase 2 implementation and findings are recorded in `phase-2-report.md` and `review-findings.md`. Do not start Phase 3 until independent review and owner approval are complete.

Do not rewrite working conversion engines or storage services. Native file pickers and necessary modal dialogs remain allowed. Preserve application/package identity, user data paths and Core/Desktop separation. Stop after each phase for a separate approval.
