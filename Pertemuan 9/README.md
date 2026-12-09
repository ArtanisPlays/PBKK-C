# PBKK C — Pertemuan 9: Instalasi & Implementasi CodeIgniter 4 (Template SB Admin)

Implementasi pengenalan **CodeIgniter 4** dengan layout dashboard **SB Admin** dan integrasi **MySQL**, terbagi menjadi dua latihan:

1. **`latihan1-biodata/`** — Halaman Biodata & Log Pembelajaran CodeIgniter 4 terintegrasi MySQL (`db_pbkk_latihan1`).
2. **`latihan2-siakad/`** — Sistem Informasi Akademik (SIAKAD) dengan Dashboard KPI SB Admin, CRUD Mahasiswa, Mata Kuliah, dan Data Dosen (`db_pbkk_siakad`).

![Pratinjau SIAKAD CodeIgniter 4](Pratinjau-SIAKAD.png)

## Cara Menjalankan

1. Impor skrip database MySQL masing-masing:
   - `latihan1-biodata/database/db_pbkk_latihan1.sql`
   - `latihan2-siakad/database/db_pbkk_siakad.sql`
2. Salin `env` menjadi `.env` dan sesuaikan kredensial MySQL Anda (`username`, `password`, `database`).
3. Jalankan peluncur di masing-masing folder:

```powershell
cd "Pertemuan 9\latihan1-biodata"
.\serve.bat
# Buka http://localhost:8081/
```

```powershell
cd "Pertemuan 9\latihan2-siakad"
.\serve.bat
# Buka http://localhost:8082/
```
