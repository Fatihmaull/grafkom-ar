# Blender Export Guide — AR Eco-Waste Sorting Guide

## Per-Model Budget (Mobile AR)

| Metric | Limit |
|--------|-------|
| Triangles | ≤ 3,000 |
| Materials | ≤ 2 (prefer 1 atlas) |
| Texture | 1024×1024 albedo max |
| Bones | ≤ 15 |
| Animation clips | ≤ 3, ≤ 2 s each |

## Export Steps

1. Scale: 1 Blender unit = 1 meter.
2. Pivot: base center of object at origin Z=0 on card surface.
3. Apply all transforms (Ctrl+A → All Transforms).
4. Triangulate only if needed; prefer quads in modeling, let Unity triangulate.
5. Export FBX 7.4 binary:
   - Forward: `-Z Forward`
   - Up: `Y Up`
   - Apply Unit: enabled
   - Apply Transform: enabled
6. Import to `Assets/Models/Waste/`.
7. Unity import settings:
   - Scale Factor: 1
   - Mesh Compression: Medium
   - Read/Write: disabled
   - Generate Colliders: off

## Naming

- `Waste_Organik_BananaPeel_LOD0.fbx`
- `Waste_Anorganik_Bottle_LOD0.fbx`
- `Waste_B3_Battery_LOD0.fbx`

## Material

Use URP/Lit or Mobile/Diffuse. Assign via `WasteCategoryData.modelPrefab` after prefab creation.
