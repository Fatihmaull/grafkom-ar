# Research Questions

## Pertanyaan Utama (RQ)

**Bagaimana merancang dan mengimplementasikan aplikasi Augmented Reality berbasis marker yang efektif secara teknis untuk mendukung edukasi pemilahan sampah pada tiga kategori (Organik, Anorganik, dan B3)?**

## Pertanyaan Turunan

| ID | Pertanyaan |
|----|------------|
| **RQ1** | Bagaimana arsitektur sistem AR (state machine, tracking handler, prefab bundle) dirancang agar mendukung alur pemindaian kartu hingga interaksi UI secara stabil? |
| **RQ2** | Bagaimana integrasi Vuforia image tracking, model 3D, dan antarmuka World Space Canvas dapat diimplementasikan pada perangkat mobile dengan kendala performa? |
| **RQ3** | Bagaimana struktur data ScriptableObject dirancang agar konten edukasi dan mini-quiz dapat dikelola secara dinamis per kategori sampah? |
| **RQ4** | Sejauh mana sistem yang diimplementasikan memenuhi kriteria fungsional dan performa berdasarkan pengujian internal? |

## Proposisi Desain

- **P1:** Marker-based AR dengan grace period tracking loss (1,75 detik) mengurangi flicker konten dibanding hide/show instan.
- **P2:** Arsitektur World Space UI dengan billboard yaw-only meningkatkan keterbacaan antarmuka pada jarak 30–40 cm.
- **P3:** Pemetaan konten via ScriptableObject memungkinkan pembaruan materi edukasi tanpa recompile kode.

## Pemetaan RQ → Bab

| RQ | Dijawab di |
|----|------------|
| RQ1 | BAB 3 (Metode), BAB 4.4 (Pembahasan) |
| RQ2 | BAB 3 (Metode), BAB 4.1–4.3 (Hasil) |
| RQ3 | BAB 3 (Metode), BAB 4.4 (Pembahasan) |
| RQ4 | BAB 4.2–4.3 (Hasil), BAB 4.4 (Pembahasan) |
