# M1 — Driving controls

## Status
Update, 28 October 2026: user reports the latest M1 automated tests completed successfully. Raw XML, counts and exact tested revision were not supplied; this is user-reported validation. M1 was merged in PR #7.

First input slice at 59b4b80: user-supplied Windows Unity 6000.6.7f1 results passed 72 EditMode and 8 PlayMode tests. Initial EditMode startup exited before producing XML; subsequent run passed.

Second slice implemented: progressive clutch bite (top quarter disengaged), low-RPM launch torque loss with idle recovery, and bounded grip loss for excessive wheelspin. This remains a simplified drag model, not a mechanical clutch simulation. Four EditMode regression cases added. User reports the Android build now runs and manual phone testing passed (28 October 2026). Screenshot shows the garage, 8 runs, 4 wins and a 15.491s best time. Exact APK commit and updated automated suite output were not supplied; the last verified automated results remain 72 EditMode + 8 PlayMode for the earlier input slice.

Numerical fallback: mechanically translated Step equations executed in JavaScript. Partial launch speed 0.00765 m/s versus full release 0.03309; idle launch bogging true; high-torque slip positive; 10-second simulation with 0.01/0.005 steps differs by 0.042 m. These checks do not validate C# compilation or Unity integration.

## Input slice
Brake uses AnalogPedal on leftStick/y; existing keyboard and shoulder bindings remain. HUD resets touch controls on pause, finish and grid reset. PlayMode coverage checks fractional brake through GameInput, pointer ownership and pause/retry release.

## Final implementation slice (28 October 2026)
Neutral is selectable below first gear; re-engagement checks predicted RPM and rejects over-rev. HUD displays N. Expert retains manual clutch and staging. Amateur assists clutch but requires manual shifts. Beginner assists clutch and upshifts; all modes still use the Stage button. Mode selection is allowed only when Ready and unpaused, retained across retries, and defaults to Expert on app restart.

Burnout heats tires from 25C to a capped 140C; grip peaks near 80C and falls on overheating. Cooling runs on the race fixed clock, so pause freezes temperature. Retry resets temperature. HUD shows tire temperature and mode-specific instructions. Existing brake, NOS limits and torque curve remain in use.

Added EditMode cases for neutral propulsion/NOS, re-engagement protection and tire heat/cool/reset, plus PlayMode mode-selection boundaries. Static code review only for this slice; Unity and Android rebuild not run in the agent environment.

## Validation checklist (latest automated completion is user-reported above)
- User reports phone manual tests passed; detailed per-case evidence and exact APK revision are not recorded.
- Latest automated tests: user reports completion; XML and exact counts were not supplied.
- Device: N -> 1, blocked high-speed re-engagement, partial brake, burnout heating/cooling and retry reset.
- Device: one race in each mode; verify automatic clutch/shifts, manual controls and readable instruction layout.
- Launch feel and reward/difficulty balance after physics changes.

## Android phone test
1. Unity Hub: install Android Build Support plus Android SDK & NDK Tools and OpenJDK for 6000.6.7f1.
2. Pull this branch with Unity closed; run EditMode and PlayMode suites.
3. Open File > Build Profiles, add/select Android and switch platform.
4. Ensure Assets/NeonQuarter/Scenes/DragStrip.unity is enabled and first in the scene list.
5. Use Development Build; leave App Bundle and Export Project off for an installable APK. Existing project settings target IL2CPP ARM64, Android API 26 minimum.
6. Phone: enable Developer options and USB debugging, connect USB and authorize this computer.
7. Select phone as Run Device and Build And Run, saving APK outside Assets.
8. Test simultaneous clutch+gas, gradual clutch release, partial brake, shifts while holding gas, pause/resume, background/resume, finish/retry and app restart/save.
9. Record phone model, Android version, commit and any failure video. Android launch and manual testing are now user-reported passes; see status above.
