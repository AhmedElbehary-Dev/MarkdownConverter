# Branch and baseline

Audit date: 2026-12-04. Baseline: `22589b759815bb7413443652d1d8153f48fa82df` (`main`, `origin/main`).

- New worktree: `C:/Users/Elbehary/source/repos/MarkdownConverter-v3-semi`
- New branch: `feature/v3-semi-workspace`, created directly at the baseline above.
- Original worktree remains on `main`; it was clean at inspection. Its running process and build output were not changed.
- `feature/v3-modern-workspace` was absent from `git branch -avv`; its last committed state is recoverable at `3b52745` in reflog history. Restored the branch name to that commit so its history remains addressable.
- GitHub Desktop stash `stash@{0}` remains untouched. It contains staged/unstaged old-branch changes and the untracked `ui-spike/` source. The spike source was restored to the new worktree from that stash.
- No reset, clean, commit, push, merge, tag, or release was performed.

The baseline is the exact requested commit and matches `origin/main`. Initial `git worktree list` showed only the original checkout; after isolation, both the original main worktree and this new feature worktree are registered separately.

## Launch/output investigation

The original live process is `C:\Users\Elbehary\source\repos\MarkdownConverter\bin\Debug\net10.0\MarkdownConverter.exe` (PID 32104). `.vscode/launch.json` targets `bin/Debug/net10.0/MarkdownConverter.dll`, and `.vscode/tasks.json` builds the root `MarkdownConverter.csproj`. The root project delegates to `src/MarkdownConverter.Desktop`; it does not launch `ui-spike`.

The production `App.axaml` loads `FluentTheme` and defines the slate/teal palette; production `MainWindow.axaml` is a 980×700 converter window. The recovered prototype has its own project and executable name (`MarkdownConverter.UiSpike`), loads `SemiTheme` and `Ursa.Themes.Semi/SemiTheme`, and defines the charcoal/purple palette. Therefore the blue/teal UI reappeared because the active launch path still starts the production app, whose current theme remains Fluent. This is a project/launch selection and expected baseline behavior, not evidence of a stale Semi/Ursa theme cache. No app was relaunched to inspect runtime theme objects; loaded theme is inferred from the verified source of the running binary's configured project.

The ignored root `bin/` and `obj/` directories may contain stale build products, but they are not the cause established above. The separate spike `bin/Debug/net10.0` also contains a previously built spike executable. Keep output directories project-specific and verify the launched executable path when doing later visual QA.
