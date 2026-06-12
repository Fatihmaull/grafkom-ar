# Vuforia Integration

## Setup

1. Install **Vuforia Engine 10.x** via Unity Package Manager (Add package from git URL or .tgz from PTC).
2. Open **Window → Vuforia Configuration** and enter your license key.
3. Create image targets in [Vuforia Target Manager](https://developer.vuforia.com/targetmanager) using marker art from `Assets/Vuforia/Markers/`.
4. Download the Unity Database and import `.xml` + `.dat` into this folder.
5. Assign the database in Vuforia Configuration.

## Scene Wiring

For each `ImageTarget_*` GameObject:

1. Add Vuforia `ImageTarget` component (select target name from database).
2. Set **Width** = `0.10` (10 cm physical card).
3. Add `CustomTrackableEventHandler` (assign `WasteCategoryData` + content bundle).
4. Add `VuforiaTrackableBridge` (forwards Vuforia events to handler).
5. Remove `SimulatedTrackableDriver` when using real Vuforia tracking.

## ARCamera

Replace the default Main Camera with Vuforia **ARCamera** prefab from Vuforia samples or create:

- ARCamera GameObject with `Camera`, `ARCamera`, and `VuforiaBehaviour`.

## Assembly

`EcoWaste.VuforiaIntegration` references `Vuforia.Unity.Engine` and compiles only when the Vuforia package is present (`VUFORIA_PRESENT` define).
