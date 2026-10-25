# Phase 3B — free-entry Night Cup

Three-round single-player knockout using the existing quarter-mile simulation and input flow.
Event toggle is available only on the ready grid; it cannot change an active/paused race.
Round 1: 240 Nm / 1,220 kg. Round 2: 285 Nm / 1,180 kg. Final: 330 Nm / 1,140 kg.
Grip and NOS duration also increase. Rivals use the same drivetrain and existing AI shifts.
This increasing power-to-weight tuning still requires gameplay balance testing on actual devices.

After a saved win, NEXT ROUND advances once. Loss, invalid run or failed save ends the cup.
Final saved win marks Champion and grants a 2,000 CR bonus in the same transaction as the
standard 1,000 CR win reward and race statistics. No separate bonus-save path exists.
Duplicate finish processing is guarded. Results use actual balance delta, including credit cap.
A complete three-win cup earns 5,000 CR, before the existing overall credit cap.

The bracket is session-local: no entry fee, no mid-cup resume or persistent trophy count.
Garage visits/application exit abandon the bracket; already saved race rewards remain.
After completion/elimination, the result action returns to Quick Race. The event toggle starts a new cup.
Selecting another event from a later round's ready grid also abandons the current cup.
Distances, PB interpretation, save schema 3 and per-car builds remain unchanged.

## Verification
184 offline metadata/JSON/lexical/asset checks passed; Unitypackage asset/hash mappings and ZIP CRC verified.
45 Unity tests are authored, including six new tournament state-machine cases and two isolated
settlement cases for full-cup payout, duplicate final handling and failed final save.
No Unity Editor/C# compiler here: compilation, all tests, visual/gameplay balance, mobile touch
and Android/iOS builds NOT RUN. Source checks are not compilation or runtime evidence.

## Runtime acceptance
1. Confirm the earlier startup exception is gone; the hotfix is included.
2. Exit garage, choose NIGHT CUP, then stage normally.
3. Win round 1: 1,000 CR once; NEXT ROUND opens round 2.
4. Win round 2: another 1,000 CR; next opens final.
5. Win final: CHAMPION and 3,000 CR; clicking results repeatedly cannot award again.
6. Lose: eliminated with normal finish reward. False-start: eliminated with no reward.
7. Return to workshop/restart game: credits persist but bracket resets.
8. Confirm Quick Race still stages, pays and restarts correctly.
9. Inspect Console and try 16:9/wide-phone layout, pause/resume and repeated cups.

## Remaining
Independent wheel animation, additional distances/opponents/art, persistent tournament history,
more complete body-kit assets, device profiling and audio polish remain future work.
This update is tournament functionality, not a claim that the full game is production-ready.
