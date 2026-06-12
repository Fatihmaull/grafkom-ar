# QA Test Matrix — Phase 6

## Device Matrix

| Platform | Device Tier | OS | Pass Criteria |
|----------|-------------|-----|---------------|
| Android | Low (3 GB RAM) | API 24-28 | 30 FPS, tracking stable 5 min |
| Android | Mid | API 30-33 | 60 FPS, all tabs responsive |
| Android | High | API 34+ | 60 FPS, particles OK |
| iOS | Mid | 15.x | 60 FPS, camera permission flow OK |
| iOS | High | 17.x | 60 FPS, no thermal throttle in 15 min |

## Functional Tests

- [ ] Cold start → camera permission → scanning overlay visible
- [ ] Each card (Organik, Anorganik, B3) triggers correct model + UI
- [ ] Tracking loss grace period (1.75 s) prevents flicker
- [ ] Tab navigation debounce prevents double-tap issues
- [ ] Quiz scoring and feedback per question
- [ ] Score ≥ 80% triggers success particles
- [ ] Multi-target: center card wins when two visible
- [ ] 30-minute offline session without crash

## Performance Targets

| Metric | Target |
|--------|--------|
| Frame time (mid Android) | ≤ 16 ms |
| Peak memory (4 GB device) | < 300 MB |
| APK/AAB size | < 150 MB |
| Battery (15 min soak) | < 15% drain |

## Accessibility

- Tab contrast ratio ≥ 4.5:1 (active vs inactive)
- Minimum touch target 44×44 dp equivalent
- Text readable at 30–40 cm viewing distance

## Profiling Checklist

1. Unity Profiler: CPU Scripts, Rendering, GPU
2. Memory Profiler: texture and mesh peaks
3. Frame Debugger: single directional light, no excess draw calls
4. Log tracking found/lost events for jitter analysis
