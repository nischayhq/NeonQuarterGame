# Phase 5B: track movement and rims

Adds 16 pooled-in-place barrier posts, a far lane edge and four inner-rim overlays using the existing wheel sprite. Rim positions are measured for the three current authored textures; update these coordinates if those textures change. Only inner rims are covered; original tyres remain. Bronze customization tints the player's rims. Rival uses muscle positions.

Rotation derives from each vehicle's simulated distance and wheel radius, quantized to 22.5 degrees. Track posts scroll from player distance. Pause holds distance, reset returns phase to zero. No per-frame object creation or texture mutation; parent hierarchy owns objects. No physics, save schema, dependencies or source bitmap changes.

Pending Unity checks: wheel centers on all 3 cars and kits; overlay clipping/sorting when cars overlap; low/high speed and pause/reset; bronze rims; wide/narrow aspect ratios, lane/road alignment, and device performance. Static validation only; visual alignment is not yet runtime verified. This branch includes preceding CI/Phase 4/5A updates for combined testing.
