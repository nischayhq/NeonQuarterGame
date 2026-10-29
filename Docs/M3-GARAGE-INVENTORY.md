# M3 — Garage and inventory

## First slice
MY CARS opens from the workshop or workbench tab. It lists owned cars only,
with their saved paint, wheels/body kit, upgrade levels and final drive.
Selecting a car loads its existing independent build through GarageManager and
persists selection. The current car is marked SELECTED; selection does not purchase
or charge anything. The DEALER button opens the existing purchase flow.
The inventory refreshes on opening and after a selection; failed saves keep the
previous selection and show the existing error.

Save schema remains v3 and the existing three-car roster is unchanged.
Runtime inventory art belongs to the workbench and is released on destruction.
No scene, prefab, package or Inspector setup is required.

## Validation
Added isolated PlayMode coverage using temporary save directories:
owned-only cards, saved build summaries, selection and reload, repeat opening,
and failed-save rollback. Existing EditMode coverage checks independent builds,
purchase persistence, migration and corrupt-save recovery.
Static diff review only for this change; Unity/Android execution is pending.

## Remaining M3
- Expand the roster to five cars with explicit save migration and matching art.
- Complete parts-inventory/equip scope beyond the existing upgrade and cosmetic system.
- Validate migration/recovery, selection, tuning and purchase flows on Android.

## Acceptance
Open MY CARS, select another owned car, verify its saved build and restart the app.
Selection and each car's upgrades/tune must persist without changing credits.
Locked cars must appear only in the dealer, not in MY CARS.
