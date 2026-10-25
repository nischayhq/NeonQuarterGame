# Neon Quarter — phase-wise rebuild

Target: the user's existing Unity 6.6 / 6000.6.7f1 project.
Delivery: Phase 1 source and original assets. Not a verified production release.

## Reference review

Pixel Car Racer's official store description lists drag/street modes, tuning, dyno, liveries, manual shifts and clutch pedals:
https://apps.apple.com/in/app/pixel-car-racer/id1068808996
Visual reference: detailed garage surroundings, side-profile cars, car information alongside the vehicle and component menus:
https://x.com/StudioFurukawa
https://motorsportformentalhealth.com/2016/11/09/pixel-car-racer/
References were inspected through web text/image search; the original game was not installed or played here.
No game files, sprites, branded logos or soundtrack recordings were extracted.

## Phase 1 — implemented in this package, awaiting Unity runtime verification

- Garage-first boot with large selected car and workshop artwork.
- Original coupe, muscle and hatchback pixel sprites with existing paint selection.
- Sunset industrial strip background, moving lane markers and two visible competitors.
- More compact race HUD, preserving New Input System touch pedals and keyboard controls.
- Original 17.78-second looping instrumental 'Afterhours'; existing volume toggle controls music and effects.
- Existing engine, tyres and NOS upgrades remain functional through GarageManager.
- Explicit Sprite/Point metadata and automatic repair of artwork imported as Texture2D.
- Descriptive startup error for a missing sprite, instead of silently drawing an empty world.
- Prior Unity 6.6 namespace/assembly fixes included.
- Schema 1 saves and existing progress preserved.

The user's screenshot showed only HUD with missing world sprites. The original PNG metadata did not specify TextureImporter settings. A likely cause was textures importing before the asset postprocessor compiled. This package addresses that import path; actual confirmation requires the user's Unity Editor.

Acceptance in Editor: open garage with car/background, switch car/paint, toggle music, go to strip, see both vehicles, stage and finish a race, return to workshop; no red Console errors. Repeat at 16:9 and a wide phone aspect ratio.

## Phase 2 — planned, not implemented

Dealership with owned-car inventory, separate part categories, wheel/body-kit choices, gear-ratio tuning and dyno graph. Requires versioned save migration and economy tests.

## Phase 3 — planned, not implemented

Burnout/staging presentation, animated wheels, shift/launch effects, multiple event distances, tournament progression, additional opponents and race-result presentation.

## Phase 4 — planned, not implemented

Dedicated pixel font, separate music/SFX sliders, more original music, layered engine audio, device layout QA, performance profiling, Android ARM64 build and iOS build/signing validation.

## Scope limits

This is an original game inspired by the reference's genre and presentation. It is not a same-to-same asset/content recreation. Current roster is three cars; there is no 100-car roster, street mode, livery editor, dyno or dealership in Phase 1. Paint currently tints the full sprite including windows/wheels; layered body-only tint is future work. Car wheels are baked into the new artwork and do not yet animate independently. Generated track background is static; lane markers scroll. UI currently uses the existing runtime font.

## Apply

Stop Play Mode. Import the enclosed NeonQuarter-Phase1.unitypackage into the existing upgraded project. No Inspector wiring is required. Allow script compilation/art import to finish, then Play DragStrip. It opens the garage.
The same source files are included under Assets for review or folder-based merge; use one import route.
This update intentionally does not replace Packages, ProjectSettings, or the user's save directory. Keep a project copy if you have made your own source changes. Roll back with your project backup; saves need no migration.

## Evidence

154 offline metadata/JSON/lexical/asset checks passed. C# lexical checking is not compilation.
20 Unity tests are authored, including a new garage-to-race/art import regression test; none were run here.
Unity compilation, Play Mode, audio listening, touch-device tests and Android/iOS builds: NOT RUN, Editor/toolchains unavailable.
Archive membership, GUID/path mapping and CRC checks are verified separately during packaging.

## Original asset production

Built-in image generation was used for project-bound original raster artwork; integrated files:
Assets/NeonQuarter/Resources/Art/workshop.png
Assets/NeonQuarter/Resources/Art/sunset.png
Assets/NeonQuarter/Resources/Art/coupe.png
Assets/NeonQuarter/Resources/Art/muscle.png
Assets/NeonQuarter/Resources/Art/hatch.png

Prompts:
1. Detailed original orthographic side-view 16-bit pixel art workshop, roller shutter, concrete brick walls, warm overhead lamps, red tool cabinets/pegboard, stacked tyres/compressor, steel ceiling beams, empty lower floor for a separate car, steel blue/cream/ochre/teal; no cars, people, UI, text or logos.
2. Transparent three-row sprite sheet of original unbranded white coupe, silver muscle coupe and pale gray hatchback, facing right in strict side elevation; crisp 16-bit pixels, dark outlines, blue windows, lamps/vents/panel seams/deep-dish wheels; no background, logos, UI or watermark.
3. Original side-view pixel street drag course at dusk: peach sky, blue mountains, industrial city, warehouse, poles/fence/guardrail, two broad horizontal asphalt lanes; indigo/teal/coral/cream; no vehicles, people, UI, logos or text.

Backgrounds were prepared at 576x384 and car rows at 192-pixel width with nearest-neighbour sampling for game use. Original music was composed procedurally from an eight-bar A-minor/F/C/G pattern using synthesized bass, lead and percussion; no samples or existing songs were used. The reproducible score is in Tools/compose_music.py.
