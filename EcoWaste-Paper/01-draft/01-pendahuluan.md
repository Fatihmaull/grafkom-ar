# BAB 1 PENDAHULUAN

## 1.1 Latar Belakang

Indonesia menghadapi tantangan serius dalam pengelolaan sampah. Data Kementerian Lingkungan Hidup dan Kehutanan menunjukkan bahwa produksi sampah nasional terus meningkat seiring pertumbuhan populasi dan aktivitas ekonomi. Salah satu akar permasalahan adalah rendahnya pemahaman masyarakat tentang pemilahan sampah berdasarkan kategorinya, khususnya perbedaan antara sampah **organik**, **anorganik**, dan **B3 (Bahan Berbahaya dan Beracun)**.

Pemilahan sampah sejak sumber (*source segregation*) merupakan prasyarat bagi daur ulang yang efektif dan pengurangan beban tempat pembuangan akhir (TPA). Namun, media edukasi konvensional—seperti poster, leaflet, dan ceramah—sering kali kurang interaktif sehingga daya tarik dan retensi pembelajaran rendah, terutama pada generasi muda yang terbiasa dengan teknologi digital.

*Augmented Reality* (AR) menawarkan pendekatan pembelajaran yang menggabungkan objek virtual dan lingkungan nyata secara real-time. Berbeda dengan *Virtual Reality* yang sepenuhnya mengganti lingkungan pengguna, AR memungkinkan pengguna melihat konten digital yang menempel pada objek fisik—seperti kartu edukasi—sehingga relevan untuk konteks pembelajaran di kelas, pameran lingkungan, atau komunitas.

Penelitian ini mengembangkan aplikasi **AR Eco-Waste Sorting Guide** (Kartu Pintar Pemilahan Sampah) yang memanfaatkan **marker-based tracking** melalui Vuforia Engine. Pengguna memindai kartu fisik per kategori sampah untuk memunculkan model 3D, panel informasi, panduan daur ulang, dan mini-kuis interaktif. Pendekatan ini dipilih karena kartu fisik mudah dicetak, tidak memerlukan infrastruktur jaringan (*offline-first*), dan lingkungan belajar dapat dikontrol—berbeda dari AR *markerless* yang lebih sensitif terhadap kondisi pencahayaan dan tekstur permukaan.

## 1.2 Rumusan Masalah

Berdasarkan latar belakang di atas, rumusan masalah penelitian ini adalah:

**Bagaimana merancang dan mengimplementasikan aplikasi Augmented Reality berbasis marker yang efektif secara teknis untuk mendukung edukasi pemilahan sampah pada tiga kategori (Organik, Anorganik, dan B3)?**

Rumusan masalah dijabarkan ke empat pertanyaan turunan (RQ1–RQ4) sebagaimana tercantum pada metadata penelitian.

## 1.3 Tujuan Penelitian

Tujuan penelitian ini adalah:

1. Merancang arsitektur aplikasi AR marker-based yang mendukung alur pemindaian kartu, penampilan konten 3D, antarmuka World Space, dan mini-quiz untuk tiga kategori sampah.
2. Mengimplementasikan sistem pada platform mobile menggunakan Unity 2022.3 LTS dan Vuforia Engine 10.x.
3. Mengevaluasi fungsionalitas dan performa sistem melalui pengujian internal oleh tim pengembang.

## 1.4 Manfaat Penelitian

### 1.4.1 Manfaat Teoritis

- Menyediakan referensi arsitektur perangkat lunak AR edukasi lingkungan yang terintegrasi (tracking, UI, data konten).
- Mendokumentasikan pola desain *state machine*, *grace period tracking loss*, dan *ScriptableObject-driven content* untuk aplikasi AR berbasis kartu.

### 1.4.2 Manfaat Praktis

- Menghasilkan aplikasi edukasi pemilahan sampah yang dapat diinstal pada perangkat Android/iOS.
- Menyediakan kartu marker fisik yang dapat dicetak untuk kegiatan edukasi lingkungan.
- Menjadi prototipe yang layak dikembangkan ke tahap uji pengguna di lingkungan sekolah atau komunitas.

## 1.5 Ruang Lingkup

Penelitian ini dibatasi pada:

- Tiga kategori sampah: Organik, Anorganik, dan B3.
- Teknologi marker-based image tracking (bukan AR geografis atau markerless).
- Platform mobile (Android sebagai prioritas utama, iOS sebagai target sekunder).
- Evaluasi internal oleh pengembang; **tidak** mencakup uji pengguna eksternal atau pengukuran efektivitas belajar jangka panjang.

## 1.6 Sistematika Penulisan

Artikel ini disusun sebagai berikut:

- **BAB 1** Pendahuluan — latar belakang, rumusan masalah, tujuan, manfaat, ruang lingkup.
- **BAB 2** Tinjauan Pustaka — teori AR, edukasi lingkungan, penelitian terkait, gap penelitian.
- **BAB 3** Metode Penelitian — pendekatan RnD, perancangan sistem, instrumen dan prosedur uji internal.
- **BAB 4** Hasil dan Pembahasan — implementasi, hasil uji, jawaban RQ, keterbatasan.
- **BAB 5** Kesimpulan dan Saran.
