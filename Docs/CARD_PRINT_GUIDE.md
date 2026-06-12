# Physical Card Print Guide

## Specifications

| Attribute | Value |
|-----------|-------|
| Print size | 10 × 10 cm square |
| Resolution | 1024×1024 px minimum (2048 for B3) |
| Lamination | Matte (anti-glare) |
| Quiet zone | 10% border — no text at edges |

## Marker Images

Place final artwork in `Assets/Vuforia/Markers/`:

- `Marker_Organik.png`
- `Marker_Anorganik.png`
- `Marker_B3.png`

## Vuforia Target Manager Workflow

1. Upload each PNG to [Vuforia Target Manager](https://developer.vuforia.com/targetmanager).
2. Verify rating ≥ 4 stars; redesign if lower.
3. Download Unity Database → import to `Assets/Vuforia/`.
4. Set `ImageTargetBehaviour.mWidth = 0.10` (10 cm) in Unity.

## Unity ImageTarget Setup

| Target | GameObject Name | mWidth |
|--------|-----------------|--------|
| Organik | ImageTarget_Organik | 0.10 |
| Anorganik | ImageTarget_Anorganik | 0.10 |
| B3 | ImageTarget_B3 | 0.10 |

Attach `CustomTrackableEventHandler` + `VuforiaTrackableBridge` on each target.
