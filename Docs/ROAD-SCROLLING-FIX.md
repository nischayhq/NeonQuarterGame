# Road scrolling correction

Baseline: 7ac5a0b9936792a117327c5228f0d9332bc11a4c, Unity 6000.6.7f1.
Evidence: user gameplay recording at 15 and 16 seconds shows stationary asphalt detail while foreground markers/buildings change position. PixelWorld renders the complete sunset image at a fixed position; its embedded asphalt was never scrolled.

Fix: slice the bottom 144/384 of the existing sunset sprite into a separate runtime sprite, overlay above the backdrop but below cars/markers, and scroll three contiguous viewport-width tiles at the same 0.28 world-units/metre as lane markers. Alternating horizontal mirroring matches neighbouring edge pixels without changing the imported artwork. Recycling preserves parity. Position depends solely on simulation distance, so stationary/paused distance holds the road still and race reset restores its origin. Destroy only the runtime sprite during teardown.

Validation performed: modified C# files parsed successfully; independent arithmetic checks passed for coverage at three viewport widths and distances through multiple wraps. Added PlayMode regression for actual renderer displacement, layer order, adjacency, wrap/reset/unchanged-distance behavior and wide viewport coverage. Unity compilation and PlayMode tests NOT executed in this environment.

Acceptance on Unity/device: accelerate and observe asphalt details and painted lines moving left together; stop/pause and verify movement stops; retry and check no jump/gap remains; watch repeated tile boundaries on wide landscape displays. Mirrored artwork preserves edge continuity but visual repetition still needs runtime review.
