# Phase 3A — staging and race feedback

## Implemented

- Three amber lamps driven directly by the race's 3/2/1-second countdown.
- Green lamp only once the authoritative state becomes Racing; false start suppresses
  green/amber and lights red during countdown. Ready shows inactive lamps.
- A paused race cannot be staged. Pause freezes both simulation and visual effects.
- Burnout smoke when Ready with brake > 0.5, throttle > 0.5 and clutch < 0.5.
  This is visual feedback only; it does not simulate wheel spin, tyre temperature or grip bonus.
- Traction smoke during low-speed racing when WheelSlip exceeds 0.25.
- Blue NOS exhaust particles gated on actual simulation NosActive, not just the NOS button.
- Fixed pool of 32 pixel particles, no per-frame spawning of GameObjects, bounded lifetime,
  reuse and cleanup on world disable/restart. Existing unlit material and white sprite are reused.
- Finish panel with both race times (DNF when missing), reaction time, finish speed,
  perfect-launch status and actual saved reward. Restart/workshop actions integrated.
- RewardCredits is zero until RecordRace successfully commits. Save failure is clearly labelled
  and no longer shows a success reward in the outcome text. Existing paid guard prevents
  duplicate race recording and duplicate Completed events.
- Reaction time measures the first post-green input with gas > 0.2, clutch <= 0.5 and a
  forward gear engaged. It is sampled on the fixed clock, not a measured real-world timing beam.
- Finish speed captures the player's crossing-tick speed; ET already uses distance interpolation.

## Scope

Quarter-mile distance, existing win/finish rewards and schema 3 are retained.
No tournament, new track distance, tyre heat model or independent wheel animation is added.
Those remain later Phase 3 work. Track background remains static with scrolling lane markers.
Current visual particles are simple square pixel puffs/flame fragments, not bespoke animated sheets.
A failed reward save is displayed honestly but no durable pending-reward retry system exists yet.

## Verification evidence

175 offline structure/JSON/metadata/asset/lexical checks passed.
36 Unity tests authored. Seven new EditMode tests cover countdown thresholds, ready/green/red
signals, duplicate settlement, failed save and invalid-run rewards. Settlement tests use isolated
temporary save paths; they do not write the player's real progress. The existing pause PlayMode
case now exits the garage before staging, avoiding a trivial pass with the garage already paused.

No Unity Editor or C# compiler is installed here. Compilation, all Unity tests, visual checks,
touch input on a device, audio and Android/iOS builds are NOT RUN. Static checks are not compilation.
Unitypackage path/hash mapping and ZIP CRC checked separately during packaging.

## Runtime checks required

1. Open the strip: no staging lights active. Hold brake + gas with clutch released: smoke appears,
   but the car remains stationary. Releasing the controls lets the smoke expire.
2. Hold clutch + gas, press STAGE: amber lamps light at 3/2/1. Release on green and launch.
3. Release clutch early while applying gas: red lamp, false start, zero reward.
4. Pause during countdown or smoke: clock and particles freeze; resume continues correctly.
5. Use NOS with sufficient RPM/throttle: blue exhaust appears only while NOS is active.
6. Finish: inspect ET, rival time, finish speed, reaction and saved reward; credit balance increases once.
7. Press RACE AGAIN repeatedly, return to workshop and stage again: no stale lights, particles or results.
8. Reimport/restart and inspect Console. Test both landscape 16:9 and a wide phone aspect ratio.

## Changed code
RaceDirector: outcome data, reaction/finish telemetry, paused staging guard and honest reward status.
RaceOverlay: pure RaceSignals timing rules plus staging/result UI.
RaceEffects: bounded world-space smoke/exhaust pool.
PixelWorld: effect composition. GameHud: overlay integration and replacement of duplicate retry control.
RaceSignalTests / RaceSettlementTests / BootTests: regression coverage.
