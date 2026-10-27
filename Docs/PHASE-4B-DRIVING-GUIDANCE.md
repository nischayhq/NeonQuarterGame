# Phase 4B: driving guidance

Adds a non-interactive HUD hint below race telemetry. Staging shows the existing 3600-4600 RPM launch window and explicitly waits for green. Racing shows build revs, shift window (84-96% of redline), late shift, shifting, or top gear. Pause, garage and finished states hide the hint. Colors supplement text rather than replacing it.

No physics, save schema, packages or scene edits. The HUD creates its own label. Authored EditMode boundary/state tests require Unity execution. Runtime layout, actual touch interaction and device testing are pending. Depends on the Windows validation branch; do not claim a validated build until CI and visual checks pass.
