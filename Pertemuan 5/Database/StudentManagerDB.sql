-- Skrip Database untuk Pertemuan 5 PBKK C: Student Management System
IF DB_ID(N'StudentManagerDB') IS NULL
BEGIN
    CREATE DATABASE StudentManagerDB;
END
GO

USE StudentManagerDB;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        Id         INT IDENTITY(1,1) PRIMARY KEY,
        NIM        NVARCHAR(20)  NOT NULL UNIQUE,
        Nama       NVARCHAR(100) NOT NULL,
        Jurusan    NVARCHAR(60)  NOT NULL,
        Gender     NVARCHAR(20)  NOT NULL,
        Email      NVARCHAR(120) NOT NULL,
        CreatedAt  DATETIME2     NOT NULL DEFAULT SYSDATETIME()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (NIM, Nama, Jurusan, Gender, Email) VALUES
    (N'5025241001', N'Dimas Pratama',     N'Teknik Informatika', N'Laki-laki', N'dimas.pratama@student.ac.id'),
    (N'5025241014', N'Nadia Kusuma',      N'Teknik Informatika', N'Perempuan', N'nadia.kusuma@student.ac.id'),
    (N'5026241008', N'Raka Wijaya',       N'Sistem Informasi',   N'Laki-laki', N'raka.wijaya@student.ac.id'),
    (N'5026241022', N'Aulia Rahmawati',   N'Sistem Informasi',   N'Perempuan', N'aulia.rahmawati@student.ac.id'),
    (N'5025241037', N'Fajar Nugroho',     N'Teknik Informatika', N'Laki-laki', N'fajar.nugroho@student.ac.id'),
    (N'5027241011', N'Salsabila Putri',   N'Teknologi Informasi',N'Perempuan', N'salsabila.putri@student.ac.id');
END
GO
