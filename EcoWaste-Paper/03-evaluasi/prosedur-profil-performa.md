# Prosedur Profil Performa (Unity Profiler)

## Persiapan

1. Build **Development** APK dengan `Autoconnect Profiler` enabled (atau sambungkan USB debugging).
2. Aktifkan `RuntimeProfilerOverlay` pada scene MainAR (opsional, `showOverlay = true`).
3. Buka **Window → Analysis → Profiler** di Unity Editor.

## Sesi Pengukuran (5 menit per tier perangkat)

1. Launch aplikasi, berikan izin kamera.
2. Mulai recording Profiler.
3. Lakukan siklus berulang (≈10×):
   - Scan kartu Organik → buka 3 tab → selesaikan kuis singkat
   - Scan Anorganik → tab Info saja
   - Scan B3 → tab Daur Ulang
   - Gerakkan kamera untuk trigger tracking loss 2–3 kali
4. Stop recording; export screenshot CPU Usage dan Memory.

## Metrik yang Dicatat

| Panel Profiler | Metrik |
|----------------|--------|
| CPU | Scripts, Rendering, UI — cari spike > 16 ms |
| GPU | Overdraw, draw calls |
| Memory | Total Used, Texture, Mesh peak |
| Rendering | Batches, SetPass calls |

## Cara Hitung FPS Rata-rata

- Dari Profiler **Timeline** → modul **CPU** → lihat frame time.
- FPS ≈ 1000 / frame_time_ms (contoh: 17 ms → ~59 FPS).
- Catat mean dari 60 detik tengah rekaman (buang 30 detik awal/akhir warm-up).

## Template Catatan

```
Perangkat: [model]
Durasi rekaman: 5:00
FPS mean: [ ]
FPS min: [ ]
Peak memory: [ ] MB
Frame time p95: [ ] ms
Catatan anomali: [ ]
```

Lampirkan screenshot ke `04-gambar/profiler-[tier].png`.
