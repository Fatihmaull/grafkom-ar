# BAB 5 KESIMPULAN DAN SARAN

## 5.1 Kesimpulan

Berdasarkan perancangan, implementasi, dan kerangka evaluasi internal pada penelitian ini, dapat disimpulkan:

1. **Arsitektur AR marker-based** untuk edukasi pemilahan sampah (Organik, Anorganik, B3) berhasil dirancang dengan pemisahan lapisan Input, Tracking, Content, dan State, serta state machine lima status yang mendukung alur pemindaian hingga interaksi kuis.

2. **Implementasi pada Unity 2022.3 LTS dan Vuforia Engine 10.x** menghasilkan aplikasi mobile *offline-first* dengan World Space UI tiga tab, mini-quiz berbasis ScriptableObject, mekanisme grace period tracking loss, dan multi-target priority.

3. **Pola data modular** melalui `WasteCategoryData` memungkinkan pengelolaan konten edukasi dan bank soal per kategori tanpa perubahan kode sumber, didukung validasi editor.

4. **Pengujian internal** mengikuti 12 skenario fungsional dan metrik performa terstandar. [DIISI: ringkasan angka setelah uji selesai — misalnya "11 dari 12 skenario Pass (91,7%) dengan FPS rata-rata 58 pada perangkat menengah".]

5. Sistem layak dikembangkan ke **tahap uji pengguna** di lingkungan pendidikan setelah pengisian data hasil uji dan penggantian aset visual final.

## 5.2 Saran

### 5.2.1 Pengembangan Produk

- Ganti model placeholder dengan aset Blender low-poly final (≤ 3000 tris) per kategori.
- Desain dan cetak kartu marker final; verifikasi rating Vuforia ≥ 4 bintang.
- Tambahkan audio umpan balik (benar/salah kuis) dan dukungan bahasa Inggris penuh.

### 5.2.2 Penelitian Lanjutan

- Lakukan **uji pengguna** dengan instrumen SUS (System Usability Scale) dan *pre-post test* pemahaman pemilahan sampah pada sampel siswa SMA atau komunitas RW.
- Bandingkan efektivitas AR vs media cetak dalam kelompok kontrol.
- Kembangkan studi longitudinal tentang perubahan perilaku membuang sampah.

### 5.2.3 Teknis

- Perluas matriks perangkat uji sesuai `03-evaluasi/` dan dokumentasikan kondisi cahaya.
- Optimasi tracking untuk lux rendah (< 300) dan marker dengan laminasi glossy.
- Pertimbangkan migrasi ke Unity AR Foundation + Vuforia jika ekosistem PTC berubah.
