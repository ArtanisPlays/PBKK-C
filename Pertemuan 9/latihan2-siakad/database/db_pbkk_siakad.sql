CREATE DATABASE IF NOT EXISTS db_pbkk_siakad CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE db_pbkk_siakad;

CREATE TABLE IF NOT EXISTS dosen (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nip VARCHAR(30) NOT NULL UNIQUE,
    nama VARCHAR(120) NOT NULL,
    bidang VARCHAR(100) NOT NULL,
    email VARCHAR(120) NOT NULL
);

CREATE TABLE IF NOT EXISTS mata_kuliah (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kode_mk VARCHAR(20) NOT NULL UNIQUE,
    nama_mk VARCHAR(120) NOT NULL,
    sks TINYINT NOT NULL DEFAULT 3,
    semester TINYINT NOT NULL DEFAULT 4,
    dosen_id INT NULL,
    CONSTRAINT fk_mk_dosen FOREIGN KEY (dosen_id) REFERENCES dosen(id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS mahasiswa (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nrp VARCHAR(20) NOT NULL UNIQUE,
    nama VARCHAR(120) NOT NULL,
    prodi VARCHAR(100) NOT NULL,
    angkatan SMALLINT NOT NULL DEFAULT 2024,
    ipk DECIMAL(3,2) NOT NULL DEFAULT 3.50,
    status ENUM('Aktif', 'Cuti', 'Lulus') NOT NULL DEFAULT 'Aktif',
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

INSERT INTO dosen (nip, nama, bidang, email)
SELECT * FROM (
    SELECT '198204152008121001', 'Dr. Hendra Kusuma, S.Kom., M.T.', 'Rekayasa Perangkat Lunak', 'hendra.kusuma@its.ac.id'
    UNION ALL
    SELECT '198609212012122002', 'Ratna Sari Dewi, S.Kom., M.Sc.', 'Pemrograman Web & Framework', 'ratna.dewi@its.ac.id'
    UNION ALL
    SELECT '199001102015041003', 'Bambang Prasetyo, S.T., M.Kom.', 'Basis Data & Cloud', 'bambang.p@its.ac.id'
) AS tmp
WHERE NOT EXISTS (SELECT 1 FROM dosen);

INSERT INTO mata_kuliah (kode_mk, nama_mk, sks, semester, dosen_id)
SELECT * FROM (
    SELECT 'EF234501', 'Pemrograman Berbasis Kerangka Kerja', 3, 5, 2
    UNION ALL
    SELECT 'EF234402', 'Manajemen Basis Data', 3, 4, 3
    UNION ALL
    SELECT 'EF234503', 'Rekayasa Kebutuhan Perangkat Lunak', 3, 5, 1
    UNION ALL
    SELECT 'EF234304', 'Pemrograman Web Lanjut', 3, 4, 2
) AS tmp
WHERE NOT EXISTS (SELECT 1 FROM mata_kuliah);

INSERT INTO mahasiswa (nrp, nama, prodi, angkatan, ipk, status)
SELECT * FROM (
    SELECT '5025241003', 'Aditya Firmansyah', 'Teknik Informatika', 2024, 3.84, 'Aktif'
    UNION ALL
    SELECT '5025241017', 'Bella Oktaviani', 'Teknik Informatika', 2024, 3.92, 'Aktif'
    UNION ALL
    SELECT '5026241009', 'Candra Wijaya', 'Sistem Informasi', 2024, 3.68, 'Aktif'
    UNION ALL
    SELECT '5026241025', 'Dina Maharani', 'Sistem Informasi', 2023, 3.79, 'Aktif'
    UNION ALL
    SELECT '5027241014', 'Eko Saputra', 'Teknologi Informasi', 2024, 3.56, 'Aktif'
    UNION ALL
    SELECT '5025231041', 'Farah Nabila', 'Teknik Informatika', 2023, 3.88, 'Cuti'
) AS tmp
WHERE NOT EXISTS (SELECT 1 FROM mahasiswa);
