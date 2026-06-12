# Lampiran: Spesifikasi Teknis Sistem

## Tabel A.1 Stack Teknologi

| Lapisan | Komponen | Versi |
|---------|----------|-------|
| Game Engine | Unity | 2022.3 LTS |
| AR SDK | Vuforia Engine | 10.x |
| Bahasa | C# | .NET Standard 2.1 |
| UI | TextMeshPro, uGUI | 3.0.9 |
| Model 3D | Blender → FBX | 7.4 binary |
| Build Android | IL2CPP | ARM64 |
| Build iOS | IL2CPP | ARM64 |

## Tabel A.2 Assembly Perangkat Lunak

| Assembly | Isi |
|----------|-----|
| EcoWaste.Core | ARSessionManager, performance, audio |
| EcoWaste.Data | WasteCategoryData, quiz structures |
| EcoWaste.AR | Tracking handler, bundle, content controller |
| EcoWaste.UI | World Space UI, tabs, quiz view |
| EcoWaste.VuforiaIntegration | VuforiaTrackableBridge |
| EcoWaste.Editor | Scene wizard, data factory, validator |

## Tabel A.3 Spesifikasi Marker

| Atribut | Nilai |
|---------|-------|
| Ukuran cetak | 10 × 10 cm |
| Resolusi digital | 1024×1024 px min |
| mWidth Unity | 0,10 m |
| Laminasi | Matte |
| Quiet zone | 10% border |
| Rating Vuforia | ≥ 4 bintang |

## Tabel A.4 Budget Aset 3D

| Metrik | Batas |
|--------|-------|
| Triangles | ≤ 3.000 / model |
| Materials | ≤ 2 / model |
| Texture | 1024² ASTC |
| Animasi | ≤ 3 clip, ≤ 2 detik |

## Tabel A.5 Target Performa Mobile

| Tier | RAM | FPS | Shadows |
|------|-----|-----|---------|
| Low | ≤ 3 GB | 30 | Off |
| Mid | 4–6 GB | 60 | Off |
| High | ≥ 6 GB | 60 | Hard (1 cascade) |

## Tabel A.6 Skrip Utama (Referensi ke EcoWasteAR)

| Kelas | Path relatif |
|-------|----------------|
| ARSessionManager | `../EcoWasteAR/Assets/Scripts/Core/ARSessionManager.cs` |
| CustomTrackableEventHandler | `../EcoWasteAR/Assets/Scripts/AR/CustomTrackableEventHandler.cs` |
| WasteCategoryData | `../EcoWasteAR/Assets/Scripts/Data/WasteCategoryData.cs` |
| TabPanelController | `../EcoWasteAR/Assets/Scripts/UI/TabPanelController.cs` |
| QuizUIController | `../EcoWasteAR/Assets/Scripts/UI/QuizUIController.cs` |
