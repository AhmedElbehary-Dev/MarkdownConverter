# Legacy cleanup plan

No files were deleted during Phase 0. Use this order after review:

1. Establish a production shell and route map; identify every startup, tray, modal, and tool-window reference.
2. Move only approved colors, typography, spacing, control dimensions, and icons into a single design resource set. Remove duplicate styles only after searching all XAML and code references.
3. Replace old visual resources in small groups. For every candidate, check `avares://` and relative source references, compiled Avalonia resources, `.csproj` inclusion, tray/icon use, build output, and installer/package manifests.
4. Review `.vscode/launch.json` and task targets so the intended project is explicit; do not change the active default until the production shell is ready and approved.
5. Reconcile packaging documentation with CI outputs and native dependencies. Do not remove binaries or installers based on README claims alone.
6. Remove an asset only after a repository-wide reference check, a clean build, output/package inspection, and recorded review.

Likely candidates for later evaluation: duplicate per-window global styles, old standalone V3 workspace controls, obsolete V3 raster waves/glows/card images, duplicated font/theme resources, and orphaned packaging scripts/manifests. These are candidates only, not approved deletion targets.

Keep historical `docs/v3/` and branch history. Label superseded design decisions as historical when documentation is revised; retain useful behavior and test evidence.
