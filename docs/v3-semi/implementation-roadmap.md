# Implementation roadmap

The original roadmap used separate review gates. The owner later authorized consolidated execution of the remaining stages on `feature/v3-semi-workspace`; this document records the completed code work and the checks still requiring a native platform environment.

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

Phase 2 implementation and findings are recorded in `phase-2-report.md` and `review-findings.md`. Metadata Viewer and Cleaner remain deferred under Phase 9 because their engine and preservation requirements are undecided.

Do not rewrite working conversion engines or storage services. Native file pickers and necessary modal dialogs remain allowed. Preserve application/package identity, user data paths and Core/Desktop separation.

## Consolidated execution status

| Stage | Status | Evidence / remaining limits |
|---|---|---|
| A — Nuvokitra rebranding | Implemented in UI, root/Desktop icons, Inno/WiX/MSIX, Linux display metadata, and README. | Builds and resource manifest checked; native screenshots and installed package upgrades remain unverified. |
| B — Existing tools | Existing conversion/storage engines retained; image/PDF thumbnail Reset/Move ownership, duplicate-path drag identity, immutable operation inputs, PDF busy-state handling, and truthful raster fallback messaging corrected. | Final Release solution/root launcher builds pass with 0 warnings/errors; 18 harness checks pass. File picker, clipboard, PDF output quality, and per-tool native screenshots remain unverified. |
| C — Settings/lifecycle | Windows sign-in startup setting now uses the existing registry entry; close-to-tray and active-operation exit guards retained. | Code/harness review only. Native hidden-window warnings, tray restore, and idle Exit remain unverified. |
| D — Security/release | AngleSharp 1.5.0, Pkcs 10.0.13, Asn1 10.0.2, and Tmds.DBus.Protocol 0.21.3 audited clean. AppImage launcher quoting error corrected; Linux shell syntax passes. | Failed workflow has no retained job logs or job records; installer/package upgrades and cross-platform integration remain unverified. No release published. |
