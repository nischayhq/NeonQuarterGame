# M2 — Race flow

M1 merged through PR #7 on 28 October 2026 at the user's request. Earlier input tests and user-reported Android playtesting are documented in M1-DRIVING-CONTROLS.md; final M1 Unity/Android regression validation remains outstanding.

## First slice: practice event
At the strip, EVENT cycles Quick Race -> Night Cup -> Practice -> Quick Race.
Practice uses the existing quarter-mile race, training rival, burnout, countdown,
false-start rules and 45-second timeout. Launch reaction, trap speed and shift review
remain available. It never saves a race, awards credits, records a win or changes the
career best, including failed attempts. PRACTICE AGAIN retains the event and selected
driving mode. Switching cars or returning to the strip retains Practice for this session.
Restarting the app defaults to Quick Race.

This is timed practice against a training rival, not an endless free-roam mode.
No new assets, packages or save schema changes are required.

## Validation
Added a PlayMode regression for event cycling/locking, successful and failed practice
settlement, duplicate completion protection, retry retention, result labels and
unchanged career stats. Source reviewed; Unity compilation and test execution are
pending because the editor/toolchain is unavailable in the agent environment.

## Remaining M2 work
- Review staging/burnout/countdown transitions on device across all driving modes.
- Tune rival difficulty and launch timing against the revised M1 physics.
- Review race rewards and progression balance separately from no-reward practice.
- Run full EditMode/PlayMode suites and Android race/retry/background checks.

## Device acceptance for this slice
1. Record credits, runs, wins and best time; choose EVENT: PRACTICE.
2. Complete a run and inspect time/reaction/shift review; all career values must stay unchanged.
3. PRACTICE AGAIN must retain Practice; repeat with a false start and timeout.
4. Event selection must be blocked while paused or after staging.
5. Cycle back to Quick Race; a completed normal race must still save its reward once.
