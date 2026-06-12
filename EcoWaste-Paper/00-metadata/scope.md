# Ruang Lingkup Penelitian

## In-Scope

- Perancangan sistem AR marker-based untuk edukasi pemilahan sampah
- Implementasi Unity 2022.3 LTS + Vuforia Engine 10.x
- Tiga kategori: Organik, Anorganik, B3 (Bahan Berbahaya dan Beracun)
- Image tracking, model 3D low-poly, World Space UI (3 tab), mini-quiz
- Arsitektur: state machine, ScriptableObject, multi-target priority
- Evaluasi internal: functional testing, performance profiling, stabilitas tracking

## Out-of-Scope

- Uji pengguna eksternal (usability test dengan responden)
- Analisis dampak perilaku sampah jangka panjang
- Cloud, gamifikasi lanjutan, multiplayer
- Location-based AR / markerless AR

## Objek Penelitian

Aplikasi mobile **AR Eco-Waste Sorting Guide** — repositori: https://github.com/Fatihmaull/grafkom-ar

## Kontribusi Ilmiah

1. Arsitektur AR edukasi sampah terintegrasi (tracking + World Space UI + quiz) dalam pipeline Unity/Vuforia
2. Mekanisme multi-target priority dan tracking loss grace period untuk stabilitas pengalaman berbasis kartu fisik
3. Pola ScriptableObject untuk konten edukasi pemilahan sampah yang dapat diperbarui tanpa redeploy kode
4. Kerangka evaluasi internal terstruktur sebagai baseline sebelum uji pengguna
