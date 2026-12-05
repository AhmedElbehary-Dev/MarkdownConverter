# Public Identity Migration Plan

1. Keep this audit documentation-only except for the tray warning visibility correction recorded in Phase 2 review evidence. Obtain independent review before Phase 2.2.
2. Add the four approved source PNGs unchanged with provenance/checksums; create reproducible platform derivatives from `brand_mark.png` only.
3. Introduce a small centralized source for display name and slogan. Update app title/sidebar/footer, About, Overview, tray labels, user-facing messages, accessibility labels and current public documentation. Keep Markdown Converter as a tool name.
4. Update only package display names and desktop shortcut labels after inspecting the generated manifests. Preserve project/assembly/namespace/executable, user data, registry values, package IDs, publisher, installer upgrade GUIDs, Linux app IDs and paths.
5. Keep GitHub repository URLs, update feed, release artifact names, update selection logic, current application version and release contracts unchanged in this initial identity change.
6. Build solution and root launcher; run the regression harness. Test fresh install, upgrade/uninstall, seeded Quick Paste data, preferences, startup registration, updater discovery, shortcut and native icon rendering on supported platforms.
7. Split audit, assets, UI, packaging/docs and verification into independent changes. Do not commit, push, merge, tag, rename repository, or release without owner authorization.

Dependencies: owner/independent review of Phase 2 and this audit; supported package matrix; installed previous-release fixtures; verified icon toolchain; separate owner decision for trademark/domain clearance.
