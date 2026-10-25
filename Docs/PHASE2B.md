# Phase 2B implementation

## Individual builds and inventory
Three CarBuild records persist engine/tyre/NOS level, paint, transmission tune, wheel finish,
body trim, and owned cosmetic masks. Credits, wins, race count, PB and audio/haptics stay global.
Old schema 1/2 owned vehicles receive deep independent copies of the previous shared upgrades
and tuning. Unowned cars stay stock. Car selection stores the previous build and loads the
selected build. All gameplay specs and dyno estimates use that selected car's active tune.
Legacy scalar save fields remain the active-car compatibility view and synchronize on commits.

Version 3 validates all three builds, tune ranges, ownership masks and gear order. Before the
first migrated save, SaveSystem retains the original source file as progress.json.pre-v3.bak.
The retained file is never overwritten by subsequent saves. The ordinary .bak still rotates.
Failed backup/write prevents the purchase commit. Older game versions reject schema 3.

## Parts UI
PARTS / SHOP / TUNE opens the workbench; PARTS tab provides three performance upgrade cards,
three wheel finishes and three body trim choices. Selection and ownership persist per car.
- Stock wheels: included; silver: 400 CR; bronze: 800 CR.
- Stock body: included; street skirt: 700 CR; track trim: 1,400 CR.
Owned cosmetics re-equip free. Insufficient-credit/equipped/max-level buttons are disabled.
Cosmetics have no performance effect. Existing engine/tyre/NOS levels retain their prior costs.

## Rendering
Garage and race use the same cached CarArt sprite variants. SpriteRenderer and UI Image stay
white rather than applying a whole-sprite color multiplier. CarArt excludes source-specific
wheel and glass regions and colors neutral body pixels. Lamps and dark details are retained.
Stock/silver/bronze are wheel FINISH variants, not separate wheel geometry. Street skirt adds
a small pixel sill extension/accent; track trim adds contrasting sill and side stripe. These
are basic cosmetic trim kits, not sculpted replacement bumpers or widebody sprite sets.
Roof/glass and wheel boundaries still need visual verification in Unity for all three cars.
The original sprites are not edited. Only three car textures require read access. Generated
variant textures are cached, point-filtered, marked non-readable after upload and destroyed
with PixelWorld. The bounded catalog permits at most 162 variants on demand, not per-frame work.

## Evidence
163 offline structure/JSON/metadata/lexical checks passed. 29 Unity tests authored, including
five Phase 2B tests for independent builds, per-car cosmetic ownership, legacy migration,
failed cosmetic writes and permanent migration backup. Tests were NOT executed.
Unity compilation, Play Mode, final rendering, mobile touch and Android/iOS builds NOT RUN.
No Unity Editor or C# compiler is available here. Static checks do not prove compilation.
Archive CRC and Unitypackage asset path/hash mapping checked during packaging.

## Runtime acceptance
- Existing credits, wins, selected car, upgrades and tune survive migration.
- Modify Kite engine/paint/tune, switch to Iron: Iron retains its own values.
- Switch back and restart: Kite changes persist.
- Buy bronze wheels on one car; another car does not get them free.
- Re-equip stock then bronze: no second charge.
- Garage and race show matching paint/wheel/trim; windows, lamps and tyres retain their colors.
- Test all three car silhouettes and all six paints for masking artifacts.
- Stage, shift, finish, collect reward, return to garage with no Console errors.
- Confirm pre-v3 backup exists after first migrated save; never delete real progress to test purchases.

## Remaining work
Separate wheel geometry/animation, custom full body-kit sprite sets, additional part types
(turbo/intake/exhaust/suspension), expanded roster, and a richer parts catalog remain future work.
Phase 3 race animation/staging/tournaments and Phase 4 device profiling/audio polish are pending.
