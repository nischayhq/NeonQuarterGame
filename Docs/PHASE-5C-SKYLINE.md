# Phase 5C: layered track skyline

Adds two original geometric skyline layers over the existing sunset bitmap. Ten buildings per layer, roof caps, selected aerials and amber window strips are composed from the existing white sprite. Far layer scrolls at 0.025 world units per simulated metre, nearer layer at 0.065; cars/track keep their own scale. Positions snap to 1/16 world-unit increments. Wrap boundaries stay outside the viewport. Structures are created once and share the existing sprite material; PixelWorld hierarchy owns their lifetime.

Pause and player finish hold scenery position because distance stops; reset returns it to its initial position. No wall-clock animations, textures, save data, packages or gameplay changes. Existing sunset art remains, car models are unchanged.

Validation: static integration and wrap-bound checks only. Unity compilation, visual composition, draw calls and device performance NOT verified. Combined visual test: 16:9, 19.5:9 and 4:3; full race, pause, restart, garage reopen and car switch. Check scenery against starting tree, guidance, cars and results. The cumulative branch includes prior Phase 4/5 changes; keep draft until those checks pass.
