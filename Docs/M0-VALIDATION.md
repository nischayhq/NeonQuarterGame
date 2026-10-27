# M0 — Combined build validation
Date: 2026-10-27
Status: Automated validation passed in user-supplied Windows terminal output; merged baseline. Detailed visual/device coverage remains limited.

## Validation update
- User supplied EditMode: 72 passed, 0 failed, 0 skipped, exit 0.
- User supplied PlayMode: 7 passed, 0 failed, 0 skipped, exit 0.
- Exact local tested SHA was not included in pasted output; no claim of independently reproduced CI validation.
- Blank-screen screenshot showed an Untitled scene. User confirmed resolution after opening DragStrip.
- User authorized merge on 2026-10-27. PRs #1–#6 merged in dependency order.
- Merged commit 3f00df650b63e25160bc1c9489caa9c8590091d0 has zero file differences from combined head 2ae0ed17d436ebd6b8c48f6a0afc81e83dad2fa2.
- No new gameplay modifications were made during merge. Android/device checks and detailed visual evidence remain outstanding.
- Sections below retain the pre-test baseline and original checklist for traceability.

## Baseline
- Reviewed gameplay commit: 05d08ed371697e42e6a1be8010b8d2e2376a2552.
- Branch: codex/phase5c-skyline.
- Open stack: #1 Windows CI → #2 guidance → #3 results → #4 garage → #5 track → #6 skyline/cockpit/road fixes.
- All six PRs are unmerged. #2–#6 are draft.
- ProjectVersion.txt: Unity 6000.6.7f1.
- Manifest: URP 17.6.0, Input System 1.20.1, Test Framework 1.8.0.
- Enabled scene: Assets/NeonQuarter/Scenes/DragStrip.unity; its meta GUID matches EditorBuildSettings.
- Run 40215420742 failed: EditMode cancelled, PlayMode and artifact upload skipped.
- No workflow run returned for the reviewed gameplay commit.
- No Unity Editor or dotnet executable available in the review environment.
- Review used GitHub files pinned to the gameplay SHA, not historical local delivery folders.

## Static observations
- Windows workflow invokes EditMode and PlayMode sequentially, retains graphics, and uploads results.
- unity-ci.ps1 rejects missing XML, zero tests, non-passing reports and nonzero Unity exit.
- SaveTests uses unique temporary directories and covers rollback, corrupt backups, schema migration and independent car builds.
- Boot/visual tests compose GameBootstrap and read the current player profile. They do not establish isolated fresh-profile coverage.
- Existing visual tests cover concentric wheel layers, pause, UI meshes, catalog images and road wrapping. These tests have NOT been executed for this baseline.
- Static review does not verify rendered quality, complete asset references, compilation, touch input or Android builds.

## Run both suites locally
Close Unity first. Do not run this and the Actions runner simultaneously on the same laptop.
Use the existing project folder and preserve any local edits. Fetch/pull only after checking status; never reset/discard to make it clean.

After updating the current branch, paste this PowerShell block:
```powershell
$env:GITHUB_SHA = (git rev-parse HEAD).Trim()
if ($LASTEXITCODE -ne 0) { throw "Run inside the NeonQuarter repository." }
$failures = @()
foreach ($suite in @("EditMode", "PlayMode")) {
    try {
        & .\Tools\unity-ci.ps1 -TestPlatform $suite
    } catch {
        $failures += "$suite : $($_.Exception.Message)"
        Write-Warning $failures[-1]
    }
}
$failures | Set-Content .\Artifacts\Unity\M0-failures.txt
if ($failures.Count -gt 0) {
    Write-Warning "M0 failed. Share Artifacts/Unity logs and XML."
} else {
    Write-Host "Both automated suites passed. Manual smoke checks remain."
}
```
Each suite can take up to 25 minutes, including first import. Let the machine remain awake.
Outputs: Artifacts/Unity/EditMode.xml, PlayMode.xml, their logs and environment metadata.
If setup fails before Artifacts/Unity exists, share the terminal error instead.
No commands here delete player saves.

## Acceptance matrix
| Criterion | Current result | Required evidence |
|---|---|---|
| Exact Unity/package baseline | Passed, static | Files listed above |
| Startup scene registration | Passed, static GUID check | Runtime boot still required |
| Compilation and Console | Not run for latest SHA | Editor log, error/warning counts |
| EditMode | Not run for latest SHA | XML counts and failures |
| PlayMode | Not run for latest SHA | XML counts and failures |
| Garage → parts → dyno → race → results → retry | Not run | Manual session and Console |
| Two gauges, pedals, wheels, moving asphalt | Not run | Race video at current SHA |
| Pause/retry/input reset | Not run | Hold/release, pause/resume and retry observations |
| Save/reload | Automated cases authored, not run | XML plus controlled manual reload |
| Android build/device | Not run | Separate target build and device evidence |

## Manual smoke pass after automated tests
1. Record commit, resolution and existing Console messages; do not clear failure evidence.
2. Garage: select each owned car; verify car/wheel alignment, readable stats and all shortcuts.
3. Parts: verify illustrations, price and ownership. Use a disposable profile for purchases; do not overwrite personal progress.
4. Dyno: confirm graph renders; change and reset a draft tune.
5. Race: check both gauges/needles, clutch/gas, shifting and NOS; confirm asphalt moves at car speed and wheels remain centred.
6. Pause with throttle held, release input, resume: verify no stuck throttle and no scenery motion while paused.
7. Finish a race; check results and one-time reward; retry twice and inspect counters and starting positions.
8. Close/reopen a disposable test profile: verify car/build/settings and earned reward persist once.
9. Record all errors and capture garage, parts and a short race video. Desktop clicks do not prove phone multitouch.

## Merge gate
Do not merge on static checks alone. Resolve test failures, verify visuals and record the tested SHA.
Integrate stacked PRs in dependency order or preserve the tested combined tree; verify the resulting main tree.
M0 remains blocked until required Editor/runtime criteria have evidence. Device coverage remains explicitly separate.
