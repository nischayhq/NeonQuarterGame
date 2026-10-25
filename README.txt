PHASE 3A STARTUP HOTFIX — Unity 6.6

Cause confirmed by screenshot: RaceOverlay.Label called Panel(Color.clear), which
unconditionally attached Image. Adding Text then failed because both derive Graphic.
The resulting null Text caused the startup NullReferenceException at RaceOverlay.cs.

Fix: transparent layout containers no longer attach Image. Text is the only Graphic
on label objects. Colored panels/buttons retain Image. GameHud and GarageWorkbench
already used this condition; the same bug was not found in those helpers.

Stop Play Mode. Import NeonQuarter-Phase3A-Startup-Fix.unitypackage into the current
project, wait for compilation, then Play again. No save deletion or scene wiring required.
This is a patch for the already installed Phase 3A update, not a standalone project.

Included regression test constructs the overlay and checks five labels, one Graphic
per label, two buttons and no unexpected logs. EditMode assembly adds Unity.ugui.
178 offline checks passed. Unity compilation and the 37 authored tests NOT RUN here.
The actual Unity startup verification remains required on your machine.
