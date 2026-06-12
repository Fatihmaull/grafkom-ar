# BAB 2 TINJAUAN PUSTAKA

## 2.1 Augmented Reality dalam Pendidikan

Augmented Reality (AR) merupakan teknologi yang menampilkan objek virtual yang dirender secara real-time di atas tampilan lingkungan nyata pengguna (Azuma, 1997; Krevelen & Poelman, 2010). Dalam konteks pendidikan, AR telah terbukti meningkatkan motivasi belajar, pemahaman konsep abstrak, dan keterlibatan siswa dibanding media statis (Ibáñez & Delgado-Kloos, 2018; Akçayır & Akçayır, 2017).

Keunggulan AR dalam edukasi meliputi: (1) pembelajaran multimodal (visual, tekstual, interaktif), (2) kontekstualisasi materi pada objek nyata, dan (3) umpan balik langsung melalui interaksi. Keterbatasannya meliputi kebutuhan perangkat keras (kamera, prosesor), konsumsi baterai, dan sensitivitas terhadap kondisi pencahayaan—terutama pada sistem berbasis marker.

## 2.2 Marker-Based vs Markerless AR

AR dapat diklasifikasikan berdasarkan mekanisme pelacakan (*tracking*). **Marker-based AR** menggunakan target gambar (*image target*) atau objek khusus sebagai acuan koordinat. **Markerless AR** memanfaatkan fitur lingkungan (SLAM, plane detection) tanpa objek referensi khusus.

| Aspek | Marker-Based | Markerless |
|-------|--------------|------------|
| Infrastruktur | Kartu/marker dicetak | Tidak perlu marker |
| Stabilitas di kelas | Tinggi (kontrol desain marker) | Bergantung lingkungan |
| Offline | Ya | Terbatas |
| Skalabilitas konten | Perlu marker per konten | Lebih fleksibel |

Untuk edukasi pemilahan sampah berbasis kartu kategori, pendekatan marker-based dipilih karena: (1) kartu dapat didistribusikan sebagai media cetak, (2) pelacakan stabil pada pencahayaan kelas rata-rata, (3) aplikasi dapat berjalan *offline-first* tanpa ketergantungan server.

## 2.3 Vuforia dan Unity sebagai Platform Pengembangan AR Mobile

Vuforia Engine merupakan SDK pelacakan visi komputer yang terintegrasi dengan Unity (PTC, 2023). Fitur utama yang relevan: *image target tracking*, penilaian kualitas marker (*star rating*), dan dukungan multi-target. Unity 2022.3 LTS menyediakan pipeline rendering, manajemen aset, dan deployment ke Android (IL2CPP, ARM64) serta iOS.

Praktik terbaik pengembangan AR mobile meliputi: pembatasan poligon model 3D (≤3000 tris untuk perangkat menengah), kompresi tekstur (ASTC), pembatasan jumlah material, dan pengaturan *frame rate* target (30–60 FPS) sesuai tier perangkat (Unity Technologies, 2023).

## 2.4 Antarmuka World Space pada AR

Berbeda dari UI *Screen Space* yang menempel pada layar 2D, **World Space Canvas** menempel pada koordinat 3D di dunia AR. Komponen penting meliputi: `GraphicRaycaster` untuk deteksi sentuhan, *billboarding* agar panel menghadap kamera, dan penyesuaian skala agar teks terbaca pada jarak 30–40 cm (Jiang et al., 2019).

Tantangan World Space UI: parallax error pada sudut miring, *raycast miss* pada layar sentuh kecil, dan biaya rendering tambahan. Mitigasi yang diterapkan dalam penelitian ini: billboard yaw-only (rotasi sumbu Y saja), *debounce* pergantian tab, dan pemilihan satu panel aktif via `SetActive` untuk efisiensi.

## 2.5 Edukasi Pemilahan Sampah

Regulasi Indonesia mengatur pengelolaan sampah melalui UU No. 18 Tahun 2008 tentang Pengelolaan Sampah. Pemilahan pada sumber menjadi kunci daur ulang. Kategori umum meliputi organik (dapat terurai), anorganik (plastik, logam, kaca), dan B3 (baterai, lampu, obat kadaluarsa).

Media edukasi digital untuk literasi sampah masih terbatas dibanding domain STEM lainnya. Integrasi AR untuk konteks lingkungan Indonesia—dengan tiga kategori lokal—masih relatif sedikit dibanding studi AR edukasi umum.

## 2.6 Penelitian Terkait

Beberapa penelitian terkait yang menjadi referensi:

- Radu et al. (2017) meninjau dampak AR terhadap pembelajaran dan menemukan peningkatan motivasi signifikan, namun dengan variasi efektivitas tergantung desain aplikasi.
- Wojciechowski & Cellary (2013) membahas evaluasi AR dalam pendidikan dengan fokus usability.
- Sulistiawati et al. (2020) mengembangkan media edukasi sampah berbasis mobile, namun tanpa komponen AR.
- Chen et al. (2022) mengimplementasikan AR untuk edukasi lingkungan dengan marker-based tracking pada platform Unity.

## 2.7 Research & Development sebagai Metode

Penelitian pengembangan (*Research & Development*) menurut Borg & Gall (1983) melibatkan siklus analisis kebutuhan, perancangan, pengembangan, validasi, dan revisi. Untuk artefak perangkat lunak, pendekatan *design science* (Hevner et al., 2004) menekankan pada produksi dan evaluasi artefak IT yang valid.

Penelitian ini memposisikan aplikasi AR sebagai artefak utama, dengan evaluasi internal (bukan eksperimen pengguna) pada tahap awal siklus RnD.

## 2.8 Gap Penelitian

Penelitian terdahulu pada domain AR edukasi dan literasi lingkungan cenderung:

1. Membahas AR edukasi secara umum tanpa arsitektur terintegrasi tracking + World Space UI + asesmen (quiz).
2. Jarang menargetkan tiga kategori sampah spesifik konteks Indonesia (Organik, Anorganik, B3).
3. Kurang mendokumentasikan pola data modular (ScriptableObject) untuk pembaruan konten edukasi tanpa redeploy kode.
4. Evaluasi sering berupa uji pengguna tanpa baseline pengujian sistem internal terstruktur.

**Gap yang diisi penelitian ini:** perancangan dan implementasi pipeline lengkap AR marker-based untuk edukasi pemilahan sampah tiga kategori, dengan arsitektur perangkat lunak terdokumentasi dan evaluasi internal terukur sebagai fondasi sebelum uji pengguna.

## 2.9 Kerangka Konseptual

```
Masalah: Rendahnya pemahaman pemilahan sampah
    ↓
Solusi: Media AR interaktif berbasis kartu fisik
    ↓
Artefak: AR Eco-Waste Sorting Guide
    ├── Marker tracking (Vuforia)
    ├── Model 3D + World Space UI (3 tab)
    └── Mini-quiz (ScriptableObject)
    ↓
Evaluasi: Pengujian internal (fungsional + performa)
    ↓
Output: Kelayakan teknis untuk tahap uji pengguna
```
