# Dual-gauge cockpit

Reference: user-supplied 33-second Pixel Car Racer gameplay video. This change uses an original dark metal dashboard with two circular numbered gauges, full needles, a central gear display, left clutch/brake, adjacent down/up shifts, separate NOS and a tall right accelerator.

RPM scale is 0–9000 with the vehicle's actual redline marked red. Speed scale is 0–320 km/h; the numeric readout retains the actual speed above the dial maximum. Needles approach live readings smoothly. AspectRatioFitter keeps each face circular as the viewport changes. Pedal travel bars read actual GameInput values, including keyboard/gamepad inputs.

Touch accelerator and clutch: press anywhere to fully depress; drag downward by one control height to release gradually; drag upward to depress again. Pointer release, cancel, focus loss, app pause and disabling still reset the value. This is position-controlled input, not physical pressure sensing. Brake remains digital, as does NOS. Existing manual clutch, sequential shift acceptance, engine and launch simulation remain authoritative. No save or tuning defaults changed.

Validation: five modified C# files parsed with the C# grammar. Existing PlayMode mesh regression now checks both gauges. Unity compilation, tests, touch input and visuals have not been run locally. Previous GetMesh API fix is retained. No packages, scene edits or Inspector wiring required.

Required acceptance: both dials visible and circular; numbered RPM aligns with redline; clutch+gas can be held simultaneously on touch; gradual clutch release launches the car; each shift tap changes at most one gear; pause/focus loss releases pedals; keyboard inputs update travel bars; wide mobile screens preserve distinct touch zones. Progressive braking, calibrated pedal response and device performance remain follow-up work.
