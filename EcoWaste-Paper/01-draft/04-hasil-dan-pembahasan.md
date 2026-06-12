# BAB 4 HASIL DAN PEMBAHASAN

## 4.1 Hasil Implementasi Sistem

Aplikasi **AR Eco-Waste Sorting Guide** berhasil diimplementasikan dengan komponen utama berikut:

| Komponen | Teknologi | Fungsi |
|----------|-----------|--------|
| AR Engine | Unity 2022.3 LTS | Rendering, lifecycle, build mobile |
| Tracking | Vuforia Engine 10.x | Image target detection |
| Scripting | C# (4 assembly) | Logika aplikasi modular |
| UI | World Space Canvas + TMP | Panel 3 tab interaktif |
| Data | ScriptableObject | Konten edukasi + quiz per kategori |
| Model 3D | Placeholder prefab | Representasi visual per kategori |

### 4.1.1 Fitur yang Diimplementasikan

1. Pemindaian tiga kartu marker: Organik, Anorganik, B3.
2. Penampilan model 3D dan panel UI mengambang di atas kartu.
3. Navigasi tab: Info, Daur Ulang, Kuis (dengan debounce).
4. Mini-quiz 3 pertanyaan per kategori dengan umpan balik dan skor.
5. Partikel sukses saat skor ≥ 80%.
6. Grace period tracking loss 1,75 detik.
7. Multi-target priority (kartu pusat layar menang).
8. Quality tier otomatis (30 FPS pada perangkat ≤ 3 GB RAM).

### 4.1.2 Struktur Repositori

Kode sumber tersedia di https://github.com/Fatihmaull/grafkom-ar dengan pemisahan assembly: `EcoWaste.Core`, `.Data`, `.AR`, `.UI`, `.VuforiaIntegration`, `.Editor`.

> **Gambar 4.1–4.3:** Screenshot aplikasi per kategori — simpan di `04-gambar/` (belum dilampirkan pada draft ini).

## 4.2 Hasil Pengujian Fungsional

Pengujian dilakukan secara internal mengikuti 12 skenario di `03-evaluasi/skenario-uji-fungsional.md`.

### Tabel 4.1 Hasil Skenario Uji Fungsional

| No | Skenario | Ekspektasi | Hasil | Status |
|----|----------|------------|-------|--------|
| 1 | Scan kartu Organik | Model + UI muncul | [DIISI] | [DIISI] |
| 2 | Scan kartu Anorganik | Konten Anorganik benar | [DIISI] | [DIISI] |
| 3 | Scan kartu B3 | Konten B3 benar | [DIISI] | [DIISI] |
| 4 | Tracking hilang | Grace 1,75 s lalu hide | [DIISI] | [DIISI] |
| 5 | Navigasi tab Info→Daur Ulang→Kuis | Tanpa error, < 1 frame hitch | [DIISI] | [DIISI] |
| 6 | Selesaikan kuis | Skor X/Y tampil | [DIISI] | [DIISI] |
| 7 | Skor ≥ 80% | Partikel sukses aktif | [DIISI] | [DIISI] |
| 8 | Dua kartu dalam frame | Kartu tengah menang | [DIISI] | [DIISI] |
| 9 | Cold start + izin kamera | Overlay scanning tampil | [DIISI] | [DIISI] |
| 10 | Sesi 30 menit offline | Tidak crash | [DIISI] | [DIISI] |
| 11 | Low-tier device FPS | FPS ≥ 30 | [DIISI] | [DIISI] |
| 12 | Validasi ScriptableObject | Semua quiz valid | [DIISI] | [DIISI] |

**Ringkasan:** [DIISI] / 12 skenario Pass (**[DIISI]%**) — target ≥ 90%.

## 4.3 Hasil Pengujian Performa

### Tabel 4.2 Metrik Performa

| Metrik | Target | Hasil Pengukuran | Status |
|--------|--------|------------------|--------|
| FPS rata-rata (mid-tier) | 60 | [DIISI] | [DIISI] |
| FPS rata-rata (low-tier) | 30 | [DIISI] | [DIISI] |
| Peak memory | < 300 MB | [DIISI] MB | [DIISI] |
| Frame time (mid) | ≤ 16 ms | [DIISI] ms | [DIISI] |
| Ukuran APK | < 150 MB | [DIISI] MB | [DIISI] |
| Drain baterai 15 menit | < 15% | [DIISI]% | [DIISI] |

Perangkat uji: [DIISI merk/model, RAM, OS]

Data profiler: lampirkan screenshot dari `04-gambar/profiler-*.png` setelah uji.

## 4.4 Pembahasan

### 4.4.1 RQ1: Arsitektur Sistem AR

State machine `ARSessionManager` memisahkan concern lifecycle aplikasi dari logika tracking. `CustomTrackableEventHandler` dengan grace period 1,75 detik mengatasi masalah flicker yang umum pada AR marker-based saat kamera bergerak cepat—sesuai proposisi P1.

Pola prefab `ARTargetBundle` per kategori memungkinkan konten (model + UI) diaktifkan/nonaktifkan atomik, mencegah UI yatim di world space saat tracking hilang.

### 4.4.2 RQ2: Integrasi Vuforia, Model 3D, dan World Space UI

Integrasi Vuforia melalui `VuforiaTrackableBridge` yang meneruskan event ke handler platform-agnostic. World Space Canvas dengan skala 0,001 dan billboard yaw-only menjaga keterbacaan teks pada jarak lengan (30–40 cm) tanpa rotasi pitch yang membingungkan—mendukung proposisi P2.

Kendala performa mobile ditangani melalui: pembatasan poligon, single directional light, quality tier otomatis, dan `SetActive` untuk panel (bukan alpha-hide).

### 4.4.3 RQ3: Struktur Data ScriptableObject

`WasteCategoryData` memisahkan konten dari kode. Penambahan pertanyaan kuis atau perubahan teks edukasi dilakukan di Unity Editor tanpa recompile—mendukung proposisi P3. Validator editor (`WasteCategoryDataValidator`) memastikan integritas data sebelum build.

### 4.4.4 RQ4: Kelayakan Sistem Berdasarkan Uji Internal

[DIISI setelah pengujian: sintesis apakah target ≥ 90% skenario Pass dan metrik performa tercapai.]

Secara desain, sistem memenuhi kriteria fungsional yang didefinisikan pada PRD. Kelayakan untuk tahap berikutnya (uji pengguna) bergantung pada kelengkapan hasil pengukuran di Tabel 4.1 dan 4.2.

### Tabel 4.3 Pemetaan RQ → Temuan

| RQ | Temuan Utama |
|----|--------------|
| RQ1 | State machine + grace period + bundle prefab → alur stabil |
| RQ2 | Vuforia bridge + World Space UI + quality tier → layak di mobile |
| RQ3 | ScriptableObject + validator → konten modular |
| RQ4 | [DIISI]% skenario Pass, FPS [DIISI] → [interpretasi] |

## 4.5 Keterbatasan Penelitian

1. **Evaluasi internal** — belum ada validasi kepuasan atau efektivitas belajar dari pengguna akhir.
2. **Cakupan perangkat** — jumlah perangkat uji terbatas; belum mencakup matriks penuh QA (3 Android + 2 iOS).
3. **Ketergantungan marker** — kualitas cetak dan pencahayaan memengaruhi tracking; glare pada laminasi mengurangi akurasi.
4. **Konten visual** — model 3D masih placeholder (primitif); aset Blender final belum diintegrasikan sepenuhnya.
5. **Konteks Indonesia** — konten edukasi bersifat prototipe; belum divalidasi ahli lingkungan.
