# BAB 3 METODE PENELITIAN

## 3.1 Jenis dan Pendekatan Penelitian

Penelitian ini menggunakan pendekatan **Research & Development (RnD)** dengan evaluasi sistem **internal**. Jenis data:

- **Kualitatif-deskriptif** pada tahap analisis kebutuhan dan perancangan arsitektur.
- **Kuantitatif-deskriptif** pada tahap evaluasi (metrik FPS, memori, persentase skenario uji berhasil).

Pengujian dilakukan oleh pengembang sebagai *internal QA*—bukan eksperimen dengan responden eksternal.

## 3.2 Tahapan Penelitian

| Tahap | Aktivitas | Keluaran |
|-------|-----------|----------|
| 1. Studi literatur | Tinjauan AR edukasi, Vuforia, pemilahan sampah | Gap penelitian |
| 2. Analisis kebutuhan | Definisi kategori sampah, alur pengguna, constraint mobile | PRD teknis |
| 3. Perancangan | Arsitektur 4 lapisan, state machine, struktur data SO | Diagram desain |
| 4. Implementasi | Unity, Vuforia, C#, aset 3D placeholder | Repositori GitHub |
| 5. Pengujian internal | Skenario fungsional + Unity Profiler | Tabel hasil uji |
| 6. Pembahasan | Pemetaan hasil ke RQ1–RQ4 | Kesimpulan |

## 3.3 Perancangan Sistem

### 3.3.1 Arsitektur 4 Lapisan

```
┌─────────────────────────────────────────────┐
│  Input Layer: ARCamera, Touch/EventSystem   │
├─────────────────────────────────────────────┤
│  Tracking Layer: Vuforia DB, TrackableHandler│
├─────────────────────────────────────────────┤
│  Content Layer: ModelAnchor, WorldUI, DataSO │
├─────────────────────────────────────────────┤
│  State Layer: ARAppStateMachine, TabController│
└─────────────────────────────────────────────┘
```

### 3.3.2 State Machine Aplikasi

Alur status aplikasi (`ARSessionManager`):

```
Idle → Scanning → TrackingFound ⇄ Interacting
                      ↓
                TrackingLost → Scanning
```

| State | Kondisi masuk | Sistem aktif |
|-------|---------------|--------------|
| Idle | Launch / keluar AR | Splash, izin kamera |
| Scanning | Mulai pemindaian | Kamera, overlay petunjuk |
| TrackingFound | OnTargetFound | Model 3D + UI World Space |
| Interacting | Sentuhan UI kuis/tab | Tab controller, quiz input |
| TrackingLost | OnTargetLost + grace period | Konten disembunyikan |

Implementasi referensi: `../EcoWasteAR/Assets/Scripts/Core/ARSessionManager.cs`

### 3.3.3 Penanganan Tracking

`CustomTrackableEventHandler` menangani:

1. **OnTrackingFound** — aktifkan bundle konten, inisialisasi data kategori, set state `TrackingFound`.
2. **OnTrackingLost** — mulai timer grace period 1,75 detik sebelum hide (mitigasi flicker).
3. **Multi-target priority** — jika dua kartu terdeteksi, kartu terdekat pusat layar yang menang.

### 3.3.4 Struktur Data Konten

`WasteCategoryData` (ScriptableObject) menyimpan per kategori:

- Identitas (nama ID/EN, ikon)
- Prefab model 3D + transform lokal
- Teks Info (deskripsi, durasi penguraian)
- Teks Recycling (instruksi daur ulang)
- Array `QuizQuestionData` (pertanyaan, jawaban, indeks benar, feedback)

Referensi: `../EcoWasteAR/Assets/Scripts/Data/WasteCategoryData.cs`

### 3.3.5 Antarmuka Pengguna

World Space Canvas per kartu:

- **Tab Info** — deskripsi dan durasi penguraian
- **Tab Daur Ulang** — instruksi pemilahan
- **Tab Kuis** — mini-quiz satu-per-satu dengan skor akhir

Komponen pendukung: `BillboardController` (yaw-only), `TabPanelController` (debounce 0,15 s), `QuizUIController`.

## 3.4 Spesifikasi Teknis

| Komponen | Spesifikasi |
|----------|-------------|
| Engine | Unity 2022.3 LTS |
| AR SDK | Vuforia Engine 10.x |
| Bahasa | C# |
| Model 3D | ≤ 3000 tris, ≤ 2 material, tekstur 1024² |
| Marker fisik | 10 × 10 cm, matte laminate, rating Vuforia ≥ 4 bintang |
| Android | API 24+, IL2CPP, ARM64 |
| iOS | 13.0+, ARM64 |
| Target FPS | 60 (mid/high), 30 (low tier ≤ 3 GB RAM) |

Detail lengkap: `05-lampiran/spesifikasi-teknis.md`

## 3.5 Lingkungan Pengembangan dan Pengujian

| Item | Spesifikasi |
|------|-------------|
| IDE | Unity Editor 2022.3.50f1 |
| Perangkat uji | [DIISI: merk/model, RAM, OS] |
| Mode uji | Build APK debug/release + Unity Editor (simulasi tombol T) |
| Alat profil | Unity Profiler, RuntimeProfilerOverlay |

## 3.6 Instrumen Pengujian

### 3.6.1 Daftar Skenario Fungsional

12 skenario uji black-box — detail di `03-evaluasi/skenario-uji-fungsional.md`

### 3.6.2 Metrik Performa

| Metrik | Target | Alat ukur |
|--------|--------|-----------|
| FPS rata-rata | ≥ 30 (low), ≥ 60 (mid) | Unity Profiler |
| Peak memory | < 300 MB | Profiler / overlay |
| Frame time | ≤ 16 ms (mid) | Profiler |
| Ukuran APK | < 150 MB | File explorer |
| Respons tab | < 100 ms (subjektif pengamat) | Stopwatch / log |

### 3.6.3 Checklist Stabilitas Tracking

- Frekuensi false lost dalam 5 menit pemindaian
- Efektivitas grace period 1,75 s
- Perilaku multi-target (dua kartu dalam frame)

## 3.7 Prosedur Pengujian Internal

1. Build APK dan instal pada perangkat uji.
2. Berikan izin kamera.
3. Jalankan setiap skenario fungsional; catat Pass/Fail dan catatan.
4. Jalankan Unity Profiler selama 5 menit sesi AR aktif; rekam FPS dan memori.
5. Uji sesi berkelanjutan 30 menit (stabilitas, tidak crash).
6. Isi tabel hasil di `03-evaluasi/hasil-uji-internal.md`.
7. Validasi data konten via menu Editor `EcoWaste → Validate All Waste Category Data`.

## 3.8 Teknik Analisis Data

- **Deskriptif kuantitatif:** mean, min, max untuk FPS dan memori; persentase skenario Pass.
- **Kualitatif:** interpretasi kegagalan uji, kondisi lingkungan (cahaya, glare), rekomendasi mitigasi.
- **Pemetaan RQ:** setiap RQ dijawab berdasarkan bukti implementasi dan tabel hasil uji.

## 3.9 Etika Penelitian

Pengujian bersifat internal oleh pengembang. Tidak melibatkan partisipasi manusia eksternal. Repositori kode bersifat publik: https://github.com/Fatihmaull/grafkom-ar
