# Phase 1 visual QA

Native Windows captures were taken from the Release root production launcher at 100% display scaling.

- `production-shell.jpg` — Overview notice and shell; shows native caption buttons, grouped sidebar, unavailable metadata rows, local-processing indicator, and version.
- `hosted-markdown-converter.jpg` — hosted production tool with active sidebar state, header, breadcrumb, and existing controls.

Observed route sequence: Overview → Markdown Converter → Quick Paste → Back → Markdown Converter. The Back action restored the matching page header and breadcrumb. UI Automation confirmed Tab focus movement. The desktop exposed only 100% scaling for this run; 125% and 150% are not claimed. Quick Paste was inspected but not captured because clipboard auto-fill showed unrelated clipboard contents.
