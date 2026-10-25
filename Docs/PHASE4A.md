# Phase 4A — audio settings, touch release and diagnostics

## Changes
- Separate MusicLevel and SfxLevel fields (0..1), saved transactionally through GarageManager.
  Existing saves default each field to 1, preserving the previous output levels and mute state.
  Existing Volume remains the master setting. Mute/unmute preserves both channel levels.
- AUDIO workbench page offers 10% increments and immediate save, master mute and TEST SFX.
  A failed save leaves the prior in-memory settings intact and reports the error.
- RaceAudio uses separate channel levels. Engine and one-shot effects follow SFX; music ducks
  during racing. All three sources mute on application pause/focus loss and restore according
  to saved settings when focus returns. This is implementation, not a verified listening result.
- AnalogPedal explicitly releases its value on cancel, disable, application pause and focus loss.
  A zero-height RectTransform no longer divides by zero. Existing pointer ownership is retained.
- Safe-area anchors are normalized and clamped; unavailable/empty screen geometry falls back
  to full-screen anchors instead of dividing by zero or producing invalid anchors.
- Read-only Editor report menu validates pipeline/material, sprites, texture readability/filtering,
  audio clips, required Input System actions and build-scene inclusion. In Play Mode it also checks
  the director/player/rival, HUD/overlay presence, startup-error overlay and duplicate UI Graphics.
  Android/iOS module support is informational, not proof of a working toolchain or successful build.

## Diagnostics
Neon Quarter / Validation / Export Current Report writes Logs/NeonQuarter-validation.txt and
reveals the file. It can also run in batch mode via NeonQuarter.Editor.ProjectDiagnostics.Export.
It does not edit assets, scenes, settings or player progress. No environment secrets or save contents
are exported. The report explicitly distinguishes skipped runtime checks and unperformed tests/builds.
It does not inspect Console history or prove that every gameplay/input path succeeds.

## Verification
190 offline structure/metadata/JSON/lexical checks passed. 53 Unity tests authored, including
four safe-area cases and four audio save/default/mute/failure cases added in this update.
The tests have NOT run. No Unity Editor/compiler is available in this environment.
Unity compilation, multi-touch cancel behavior, background/foreground transitions, audio listening,
frame-time profiling and Android/iOS builds remain NOT RUN. ZIP CRC and Unitypackage source mappings
are checked during packaging. A configuration report is not a test-suite or device-build result.

## Runtime acceptance
1. Confirm startup and the prior Night Cup still work.
2. Set music to 20%, SFX to 80%; restart and verify values remain.
3. Mute all then unmute: the 20/80 channel values must remain unchanged.
4. TEST SFX follows SFX level; music follows music level independently.
5. Hold touch gas, pause/change focus, return: gas must not remain stuck without a fresh touch.
6. Verify two-finger clutch+gas and gear button use on an actual phone.
7. Try 16:9/wide landscape and a notched phone; pedals must remain inside usable screen bounds.
8. Export the report in Play Mode and inspect all FAIL entries.

## Remaining release gates
Independent wheel animation, richer body-kit artwork, more tracks/distances and other deferred
content remain pending. Device profiling, actual Unity test execution, Android ARM64 build/test,
iOS Xcode/signing/device checks, and visual/audio review are still required for a production release.
This package does not claim the game is complete or device-tested.

Input System reference checked:
https://github.com/Unity-Technologies/InputSystem/blob/develop/Packages/com.unity.inputsystem/Documentation~/create-custom-on-screen-control.md
