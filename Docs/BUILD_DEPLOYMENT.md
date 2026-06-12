# Build & Deployment Guide

## Prerequisites

- Unity 2022.3 LTS
- Vuforia Engine 10.x (license key in Vuforia Configuration)
- Android SDK / JDK 11+ (Android)
- Xcode 14+ (iOS)

## Android Release Build

### Player Settings

| Setting | Value |
|---------|-------|
| Scripting Backend | IL2CPP |
| Target Architectures | ARM64 |
| Min API | 24 |
| Graphics APIs | Vulkan, OpenGLES3 |
| Internet Access | Not required |

### Build Steps

1. File → Build Settings → Android
2. Switch Platform
3. Player Settings → verify IL2CPP + ARM64
4. Build App Bundle (AAB) or APK
5. Output: `Builds/Android/EcoWasteAR.aab`

### Manifest Permissions

Ensure `CAMERA` permission is present (auto-added by Vuforia).

## iOS Release Build

| Setting | Value |
|---------|-------|
| Target minimum iOS | 13.0 |
| Architecture | ARM64 |
| Camera Usage Description | "Required to scan waste sorting cards in AR" |

Build → Archive → Distribute via TestFlight or Ad Hoc.

## IL2CPP Stripping

`Assets/link.xml` preserves Vuforia and EcoWaste assemblies.

## Post-Build Package

Include in deployment zip:

- APK/AAB or IPA
- `Docs/CARD_PRINT_GUIDE.md` (print-ready card PDF when available)
- `Docs/USER_GUIDE.md`
- Vuforia marker source images
