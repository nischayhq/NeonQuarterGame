# Phase 2A — dealership, tuning and analytical dyno

## Implemented

- Owned-car inventory for the three existing car designs. New profiles own Kite GT;
  Iron V8 costs 6,000 CR and Sparrow RS 4,000 CR. Purchase also selects the vehicle.
- Owned-only cycling/selection, insufficient-balance rejection, duplicate purchase rejection.
- Save-before-commit purchase behavior: a failed write does not spend credits or grant a car.
- Six adjustable ratios plus final drive, draft/reset/apply workflow. Ratios must strictly
  descend and remain in 0.5–4.5; final drive in 2–6. Invalid and nonfinite input is rejected.
- Applied tuning feeds the same VehicleSpec used by the race simulation.
- Dyno torque and power curves use DragSimulation.TorqueAt. Power is calculated as
  Nm * RPM / 7127 (mechanical horsepower approximation). Gold torque and blue power
  use separate normalized vertical scales, explicitly labelled. Peak numeric values appear above.
- Garage modal with dealership/tune/dyno tabs and close control; race mode closes it.
- Race car artwork enlarged approximately 18 percent relative to Phase 1.

## Save migration

Schema 1 is migrated in memory to schema 2 after deserialization and before validation.
A new save action persists version 2 using the existing atomic/backup save path.
Existing profiles keep all three cars because all were available without buying in Phase 1.
Credits, upgrades, paint, settings, wins/races, PB and selected vehicle remain intact.
Future schemas still block startup. Gear arrays are deep-copied to prevent draft/snapshot mutation.
An older game version cannot load schema 2. A project/source rollback needs a corresponding
pre-upgrade save backup; the normal .bak rotates and is not a permanent migration archive.

## Evidence

The user's two screenshots confirm Phase 1's garage and race artwork are rendering on
Unity 6.6. They do not establish device performance, full race correctness or audio quality.
157 offline structure/metadata/JSON/lexical checks passed for this update.
24 Unity tests are authored, including four new economy/migration/tuning regression tests.
No Unity Editor or C# compiler is installed here: compilation, those tests, actual UI layout,
Play Mode and device builds are NOT RUN. Lexical checks do not establish C# compilation.

## Runtime acceptance checks

1. Existing 1,400 CR / 2 wins / 4 races profile preserves those values and prior upgrades.
2. SHOP / TUNE / DYNO opens without allowing taps through the panel.
3. Existing profile shows all three cars OWNED; selecting changes the garage/race vehicle.
4. New-profile purchase behavior is exercised by the included isolated EditMode tests,
   never by deleting the user's actual save.
5. Change gear 1 and final drive, close without APPLY: saved ratios remain unchanged.
6. Reopen, change, APPLY, restart: values persist and BuildSpec uses them.
7. Set gear 2 >= gear 1: APPLY rejects it without changing the saved tune.
8. Dyno plots torque/power and displays peaks; upgrading engine raises those peaks.
9. Close the modal, go to the strip, complete a race, return to garage.
10. Repeat on 16:9 and wide-phone aspect ratios; inspect Console for errors.

## Still pending

This is Phase 2A, not the whole Phase 2. Upgrade levels and transmission tune are still
shared across the garage, as explicitly stated in the tuning UI. Individual car builds,
expanded parts inventory/categories, body kits and wheel selection remain Phase 2B work.
Paint still tints the complete sprite, including wheels/windows. Layered paint rendering
is still pending. Dyno is an analytical graph, not an animated physical dyno pull.
Phase 3 race animations/modes and Phase 4 mobile/audio polish are not implemented.

## Files

ProgressData.cs and SaveSystem.cs: validated version 2 migration and isolated tune arrays.
GarageManager.cs: ownership, purchases, selection and tune commits.
GarageWorkbench.cs: garage tabs and procedural dyno UI graph.
GameHud.cs: entry point, lifecycle and refresh integration.
PixelWorld.cs: larger race cars.
SaveTests.cs: migration, purchase persistence, invalid tune and failed-write tests.

Import package targets Assets only; Packages, ProjectSettings and persistentDataPath files
are never included or overwritten by the asset import itself. The gameplay save path is
updated only by normal player save actions.
