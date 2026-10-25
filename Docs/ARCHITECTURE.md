# Architecture

`GameBootstrap` is the composition root. Its scene contains no external Inspector dependencies.
`GameInput` owns an instantiated InputActionAsset. On-screen controls use the Input System virtual Gamepad.
`RaceDirector` owns the fixed simulation clock, race state, countdown, finish interpolation and one-time reward settlement.
`CarPhysicsController` adapts Unity to `DragSimulation`, which uses SI units and no Unity types.
`GearShiftSystem` owns gear state, shift delay and clutch/downshift validation.
`GarageManager` validates purchases against the current balance and commits storage before swapping live progress.
`SaveSystem` owns a 64 KB bounded versioned JSON file and `.bak` backup in Application.persistentDataPath.
`PixelWorld`, `GameHud` and `RaceAudio` observe gameplay and do not own progression state.

Physics uses a 100 Hz fixed clock. It models longitudinal acceleration rather than Rigidbody2D collisions or suspension.
Visual scroll is independent of simulated metres. Both cars use the same engine force and tyre caps.
Gears are one-based; neutral is supported in the core simulation. A manually requested shift temporarily disengages torque.
Downshifts that predict RPM beyond redline are rejected.

Save writes occur at purchases, appearance/settings changes and completed races. They do not occur in hot update loops.
File.Replace provides the primary path. A platform-not-supported fallback preserves a recoverable backup across a
possible interrupted rename. A corrupt primary attempts backup; corrupt-all and future-schema saves block startup,
preserving files. No save schema upgrade is needed yet: v1 is the only shipped schema.

Rendering uses URP 2D unlit sprites with point filtering, no mipmaps/compression/MSAA/HDR/post-processing,
16 pixels per unit, 384x216 reference resolution and integer render-texture upscale.
The unlit material is a Resources asset to retain the shader in player builds.

No existing project was supplied. This is a new project; there were no baseline Unity errors to classify.
