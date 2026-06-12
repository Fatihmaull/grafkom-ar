# Skenario Uji Fungsional (Internal QA)

**Tester:** [Diisi nama pengembang]  
**Tanggal:** [DIISI]  
**Build:** [DIISI versi APK / commit hash]  
**Perangkat:** [DIISI merk, model, OS, RAM]

## Instruksi

1. Centang **Pass** atau **Fail** per skenario.
2. Tulis catatan jika Fail (kondisi reproduksi, screenshot).
3. Hitung persentase: (Pass / 12) × 100%. Target ≥ 90%.

| No | ID | Skenario | Langkah Uji | Ekspektasi | Pass | Fail | Catatan |
|----|-----|----------|-------------|------------|------|------|---------|
| 1 | F01 | Scan Organik | Arahkan kamera ke kartu Organik, tahan 1 dtk | Model + UI World Space muncul, state TrackingFound | ☐ | ☐ | |
| 2 | F02 | Scan Anorganik | Ulangi untuk kartu Anorganik | Konten berbeda (judul, teks, model) | ☐ | ☐ | |
| 3 | F03 | Scan B3 | Ulangi untuk kartu B3 | Konten B3 benar | ☐ | ☐ | |
| 4 | F04 | Tracking loss | Gerakkan kamera menjauh dari kartu | Konten tetap ≤1,75 dtk lalu hilang; tidak flicker berlebihan | ☐ | ☐ | |
| 5 | F05 | Navigasi tab | Ketuk Info → Daur Ulang → Kuis | Satu panel aktif; transisi mulus | ☐ | ☐ | |
| 6 | F06 | Selesaikan kuis | Jawab 3 pertanyaan Organik | Skor X/3 ditampilkan | ☐ | ☐ | |
| 7 | F07 | Partikel sukses | Jawab benar ≥80% | Partikel aktif | ☐ | ☐ | |
| 8 | F08 | Multi-target | Tampilkan 2 kartu sekaligus | Hanya kartu terdekat pusat layar yang aktif | ☐ | ☐ | |
| 9 | F09 | Cold start | Instal fresh, buka app | Izin kamera → overlay scanning | ☐ | ☐ | |
| 10 | F10 | Stabilitas 30 menit | Gunakan app 30 menit bergantian kartu | Tidak crash/ANR | ☐ | ☐ | |
| 11 | F11 | Low-tier FPS | Uji di perangkat ≤3 GB RAM | FPS ≥ 30 (Profiler/overlay) | ☐ | ☐ | |
| 12 | F12 | Validasi data | Jalankan EcoWaste → Validate All | 0 issue pada WasteCategoryData | ☐ | ☐ | |

## Ringkasan

- **Total Pass:** [DIISI] / 12
- **Persentase:** [DIISI]%
- **Status keseluruhan:** ☐ Lulus (≥90%) ☐ Perlu perbaikan
