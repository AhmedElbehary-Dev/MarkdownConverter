# Previous branch recovery

Comparison: baseline `22589b759815bb7413443652d1d8153f48fa82df` to last committed old-branch state `3b52745`. The old branch ref was absent at audit start and has been restored at that commit. Its previous dirty/staged state remains untouched in `stash@{0}`.

The branch contains substantial shell changes plus useful function changes and tests. It also introduces explicitly rejected glossy/background/raster assets and a blue visual direction. Do not merge it wholesale.

| Candidate | Evidence | Recommendation |
|---|---|---|
| Centralized navigation/breadcrumb/back state | `WorkspaceNavigationState.cs`, `WorkspacePageHeader` | Review state transitions and failure handling, then port independently if still needed. |
| Single primary workspace shell | `MainWindow` and hosted Markdown Converter view changes | Rebuild against Semi/Ursa design; do not reuse old visual shell. |
| Tool-state preservation | Workspace/navigation changes and view lifetimes | Verify old/new view ownership and command routing before port. |
| Thumbnail disposal | PDF editor changes | Inspect exact disposal and UI binding lifetime; add focused regression before recovery. |
| Navigation failure handling | Workspace code and `tests/MarkdownConverter.Tests/Program.cs` additions | Review tests and exception cases; candidate for independent port. |
| Conversion regressions | `MainViewModel`/format changes and harness additions | Compare tests to baseline, retain useful assertions independently. |
| Image order and rotation | Image-to-PDF view/service changes in old branch | Review separately; preserve user's prior edits and test output ordering/rotation. |
| Old visual resources | Blue waves/glow PNGs, glossy PNG cards, old shared styles | Do not recover; obsolete by owner decision. |
| Dependency/security findings | Existing audit docs and branch reports | Revalidate against this baseline/current advisories; do not assume prior status remains current. |

The branch diff is 66 paths (1,718 insertions/997 deletions) and is therefore not a safe unit of recovery. No code was cherry-picked or merged in Phase 0.
