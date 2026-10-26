# Wheel stability and illustrated workshop

The previous race wheel rotated a crop from the complete car image over a still-visible baked wheel. The crop could include asymmetric bodywork; rotation was also snapped to 22.5-degree steps. Race bodies now have circular wheel cutouts sharing the same axle coordinates as separate, concentric tyre and rim layers. The tyre outline stays fixed, while the rim rotates continuously from interpolated simulation distance. Pause freezes rotation; resetting distance resets the visual samples. Stock, silver and bronze rims have distinct finishes, with a multi-spoke silver option.

The garage preview retains complete car sprites. Wheel tint masks now use the same measured axle coordinates as the race bodies. Wheel layers are presentation only and do not change grip, torque, transmission, race results or saves.

The HUD has a mesh tachometer, pedal/shift symbols, chamfered buttons, a separate gear display and round starting-tree lamps. Results emphasize player and rival elapsed times. The garage shortcuts open the illustrated catalog before a purchase. Catalog cards contain artwork, prices, upgrade stages and equipped indicators. Existing affordability, ownership and persistence rules stay in GarageManager.

## Artwork

`Assets/NeonQuarter/Resources/Art/parts-atlas.png` is a new original image generated with the built-in image generation tool. It is a 1254 x 1254 atlas with nine equal 418 x 418 cells, sliced once by GarageArtwork. The source PNG stays in Resources, imports with point filtering and no mipmaps, and is stored as a normal Git binary under the existing Art override. Runtime slices are disposed with their HUD; the imported texture is not destroyed. The body-kit illustrations are catalog artwork for the existing trim options, not new car meshes.

Generation prompt:

> Use case: stylized-concept. Asset type: ONE game UI sprite atlas for original pixel drag racer Neon Quarter. Create a precisely aligned 3 columns by 3 rows sprite sheet, square canvas 1536x1536 if possible, every cell equal size, no gaps between cells. Each of the 9 cells has uniform solid very dark midnight navy background #101b28, no gradients or scenery, no text, no labels, no numbers, no borders. Center each isolated automotive part within middle 65 percent of its cell with generous empty margins. Pixel art 1990s premium detailed inventory sprites, crisp chunky stepped edges, limited palette metallic silver, blue gray, teal highlights and warm gold, consistent upper-left lighting, readable silhouettes. Row 1 left to right: detailed performance engine block with red valve cover; wide performance racing tyre three quarter view; blue nitrous oxide bottle with brass valve. Row 2 left to right: straight-on circular black tyre with dark silver five-spoke wheel; straight-on circular black tyre with polished silver multi-spoke wheel; straight-on circular black tyre with bronze five-spoke wheel. Row 3 left to right: stock silver car front bumper assembly; sporty dark side skirt pair and small front splitter; carbon racing splitter and rear spoiler assembly with gold highlights. Objects remain fully separated inside their equal cells. No branding, no lettering, no UI mockup. Deliver only atlas artwork.

## Diagnostics compatibility

ProjectDiagnostics uses FindAnyObjectByType for single components. Collection queries use the overload without a sorting argument on Unity 6000.6+, and the explicit unsorted overload on older supported editors. This addresses the four CS0618 sites shown in the supplied screenshot without suppressing warnings.

Reference: https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/object/findobjectsbytype

## Validation and remaining checks

- Source car PNG hashes match the current GitHub branch; axle calibration uses those assets.
- All changed C# parsed with the tree-sitter C# grammar; this is syntax validation, not Unity compilation.
- Atlas dimensions, metadata GUID uniqueness, resource wiring and final diff checked locally.
- Added three EditMode mask cases and two PlayMode integration tests for catalog artwork, UI Graphic composition, concentric wheel layers and pause behavior. These tests have not run in Unity in this environment.
- No local Unity Editor is available. A Windows runner run was pending during implementation. A passing build or device result is not claimed.
- Required live checks: all three cars at launch/high speed/braking/reset/pause; silver/bronze equipment; catalog purchases and locked states; results, touch input and 16:9/19.5:9 layout. Bilinear filtering is limited to generated rotating wheel layers and round lamps; original car/background pixel textures remain point-filtered.

No Inspector wiring, new packages, save migrations or scene edits are required. Pull the branch with Unity closed, then reopen and let imports finish.
