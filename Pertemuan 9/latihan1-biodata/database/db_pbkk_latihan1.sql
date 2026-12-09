CREATE DATABASE IF NOT EXISTS db_pbkk_latihan1 CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE db_pbkk_latihan1;

CREATE TABLE IF NOT EXISTS biodata (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nama VARCHAR(120) NOT NULL,
    nim VARCHAR(30) NOT NULL,
    prodi VARCHAR(100) NOT NULL,
    kelas VARCHAR(50) NOT NULL,
    email VARCHAR(120) NOT NULL,
    kota VARCHAR(80) NOT NULL,
    bio TEXT,
    skills VARCHAR(255)
);

CREATE TABLE IF NOT EXISTS catatan_belajar (
    id INT AUTO_INCREMENT PRIMARY KEY,
    judul VARCHAR(150) NOT NULL,
    topik VARCHAR(80) NOT NULL,
    ringkasan TEXT NOT NULL,
    status ENUM('Selesai', 'Berjalan') DEFAULT 'Selesai',
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO biodata (nama, nim, prodi, kelas, email, kota, bio, skills)
SELECT 'Mahasiswa PBKK C', '5025241000', 'Teknik Informatika', 'PBKK C (2026)', 'mahasiswa@its.ac.id', 'Surabaya',
       'Mahasiswa Teknik Informatika yang sedang mendalami pengembangan aplikasi desktop (.NET/WPF) dan web framework modern (CodeIgniter 4 & Laravel).',
       'C#,WPF,SQL Server,PHP 8,CodeIgniter 4,MySQL,Bootstrap 5'
WHERE NOT EXISTS (SELECT 1 FROM biodata);

INSERT INTO catatan_belajar (judul, topik, ringkasan, status)
SELECT * FROM (
    SELECT 'Instalasi CodeIgniter 4 & Konfigurasi .env', 'Setup CI4', 'Mengaktifkan ekstensi intl & mysqli, mengatur baseURL serta koneksi MySQL pada file .env.', 'Selesai'
    UNION ALL
    SELECT 'Integrasi Template SB Admin 2', 'UI & Layout', 'Menerapkan sidebar, topbar, dan kartu statistik SB Admin sebagai layout utama di Views.', 'Selesai'
    UNION ALL
    SELECT 'Koneksi Database MySQL dengan Model CI4', 'Model & Query', 'Membaca dan menyimpan data profil serta catatan belajar menggunakan CodeIgniter\\Model.', 'Selesai'
    UNION ALL
    SELECT 'Persiapan Studi Kasus SIAKAD', 'Latihan 2', 'Merancang tabel mahasiswa, mata kuliah, dan dosen untuk latihan berikutnya.', 'Berjalan'
) AS tmp
WHERE NOT EXISTS (SELECT 1 FROM catatan_belajar);
