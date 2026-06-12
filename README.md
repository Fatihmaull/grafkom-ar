# AR Eco-Waste Sorting Guide (Kartu Pintar Pemilahan Sampah)

Marker-based educational AR app built with **Unity 2022.3 LTS**, **Vuforia Engine**, and **C#**. Users scan physical waste-category cards (Organik, Anorganik, B3) to view 3D models and an interactive World Space UI with Info, Recycling, and Mini-Quiz tabs.

**Journal paper draft:** see [`EcoWaste-Paper/`](EcoWaste-Paper/) for the IMRaD article (separate from Unity source).

## Quick Start

1. Open this folder in **Unity 2022.3 LTS** (or newer 2022.3 patch).
2. Install **Vuforia Engine 10.x** and configure your license key.
3. Run menu: **EcoWaste → Generate Default Project Assets**
4. Run menu: **EcoWaste → Build MainAR Scene**
5. Import Vuforia image target database (see `Assets/Vuforia/README.md`).
6. Press Play — use **T** key on each target stub to simulate tracking (without Vuforia).

## Project Structure

```
Assets/
├── Scripts/
│   ├── Core/       ARSessionManager, performance, quality tiers
│   ├── Data/       WasteCategoryData, quiz ScriptableObjects
│   ├── AR/         Tracking handlers, bundles, content controller
│   └── UI/         World Space canvas, tabs, quiz, billboard
├── Vuforia/        Database + VuforiaTrackableBridge integration
├── Editor/         Scene wizard, data factory, validation, builds
├── Data/           WasteCategory_*.asset (generated)
├── Prefabs/AR/     Bundle templates and placeholder models
└── Scenes/         MainAR.unity (generated)
Docs/               Blender, cards, QA, build, user guides
```

## Core Systems

| System | Script | Purpose |
|--------|--------|---------|
| State machine | `ARSessionManager` | Idle → Scanning → TrackingFound → Interacting → TrackingLost |
| Tracking | `CustomTrackableEventHandler` | Grace period, show/hide content |
| Vuforia bridge | `VuforiaTrackableBridge` | Forwards Vuforia observer events |
| Multi-target | `MultiTargetPriorityController` | Center-screen card wins |
| Tabs | `TabPanelController` | Debounced 3-panel navigation |
| Quiz | `QuizUIController` | ScriptableObject-driven Q&A + scoring |
| Data | `WasteCategoryData` | Per-category content and quiz bank |

## Editor Menu (EcoWaste)

- **Generate Default Project Assets** — SO data + placeholder 3D prefabs
- **Build MainAR Scene** — Full scene with 3 target stubs
- **Validate All Waste Category Data** — Quiz integrity checks
- **Build/Android APK** — Release build to `Builds/Android/`

## Mobile Targets

- Android API 24+, IL2CPP, ARM64
- iOS 13+, ARM64
- Offline-first, camera permission required

## Documentation

- [Blender Export Guide](Docs/BLENDER_EXPORT_GUIDE.md)
- [Card Print Guide](Docs/CARD_PRINT_GUIDE.md)
- [QA Test Matrix](Docs/QA_TEST_MATRIX.md)
- [Build & Deployment](Docs/BUILD_DEPLOYMENT.md)
- [User Guide](Docs/USER_GUIDE.md)

## Definition of Done (v1.0)

See PRD appendix in project plan. Run **EcoWaste → Validate All Waste Category Data** before release builds.
