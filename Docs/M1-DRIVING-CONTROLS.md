# M1 — Driving controls

Status: Started; integration inspected, implementation pending.

## First slice: progressive brake and pedal lifecycle
GameHud currently gives GAS and CLUTCH AnalogPedal, while BRAKE uses OnScreenButton. GameInput already reads Brake as float and DragControls defines Brake as a Value/Axis action. The touch binding currently uses leftShoulder, which must be verified for fractional values before adopting it for progressive touch input. Preserve physical keyboard/gamepad controls.

Extend the existing pedal implementation; do not add a second input manager. Verify pointer ownership, simultaneous gas/clutch/brake, full-to-partial drag, release, cancel, focus loss, disable, garage, pause, finish and retry. Add meaningful input integration coverage and verify fractional values reach simulation. Keep updates on this branch until Unity tests pass.

## Subsequent slices
1. Clutch bite point, bogging and wheelspin with repeatable physics tests.
2. Neutral and valid up/downshift boundaries, RPM and ratio consistency.
3. Brake/traction/NOS balancing and burnout temperature.
4. Assisted versus manual difficulty and explicit control instructions.

## Acceptance
- Half pedal travel produces fractional input through GameInput, not just a visual bar.
- Independent touches do not steal each other's pedal ownership.
- Release/cancel/pause/focus loss cannot leave a touch pedal active.
- Keyboard inputs remain usable.
- Existing 72 EditMode and 7 PlayMode baseline cases plus new relevant cases pass.
- Phone multitouch and driving feel require actual device checks.

No gameplay changes are claimed by this planning commit.
